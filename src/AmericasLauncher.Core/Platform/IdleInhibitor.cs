// SPDX-License-Identifier: GPL-2.0-only
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using Tmds.DBus.Protocol;

namespace AmericasLauncher.Platform;

/// <summary>
/// Keeps the screen on while a game runs (Linux). A gamepad does not count as activity for the desktop, so without
/// this the screen dims, blanks or locks in the middle of a game. In order of preference:
/// org.freedesktop.ScreenSaver.Inhibit (KDE, COSMIC, Xfce, GNOME's compatibility service), then GNOME's
/// org.gnome.SessionManager.Inhibit (idle), both on the launcher's own D-Bus connection, which the session bus ends
/// with the launcher, so a crash never leaves the screen held on; then on a plain X11 desktop without either,
/// <c>xset s off -dpms</c>, with the earlier values put back on release. Like VODKA Linux's inhibit_idle.
/// </summary>
public sealed class IdleInhibitor
{
    private const string AppName = "Americas Launcher";

    private readonly SemaphoreSlim _gate = new(1, 1);
    private Connection? _bus;
    private (string Service, string Path, string Interface, string Release, uint Cookie)? _held;
    private XsetState? _xset;

    /// <summary>What holds the screen ("org.freedesktop.ScreenSaver", "xset"), or null when nothing does.</summary>
    public string? HeldBy { get; private set; }

    /// <summary>Holds the screen on; nothing happens when it already is, or when the desktop offers no way.</summary>
    public async Task HoldAsync(string reason, Action<string>? log)
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            if (HeldBy != null) return;
            HeldBy = await TryDBusAsync(reason).ConfigureAwait(false) ?? await TryXsetAsync().ConfigureAwait(false);
            log?.Invoke(HeldBy != null
                ? $"[..] Keeping the screen awake while the game runs ({HeldBy}). Settings > Linux turns this off."
                : "[..] This desktop offers no way to keep the screen awake: if it blanks during play, lengthen its screen timeout.");
        }
        finally { _gate.Release(); }
    }

    /// <summary>Lets the screen sleep again; nothing happens when it is not held.</summary>
    public async Task ReleaseAsync(Action<string>? log)
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            if (HeldBy == null) return;
            if (_held is { } held && _bus is { } bus)
            {
                try { await CallAsync(bus, held.Service, held.Path, held.Interface, held.Release, "u", (ref MessageWriter w) => w.WriteUInt32(held.Cookie)).ConfigureAwait(false); }
                catch (Exception) { /* closing the connection below ends it too */ }
            }
            _bus?.Dispose();
            _bus = null;
            _held = null;
            if (_xset is { } before)
            {
                foreach (var args in XsetRestoreArgs(before)) await RunAsync("xset", args).ConfigureAwait(false);
                _xset = null;
            }
            HeldBy = null;
            log?.Invoke("[..] The screen can sleep again.");
        }
        finally { _gate.Release(); }
    }

    private async Task<string?> TryDBusAsync(string reason)
    {
        if (string.IsNullOrEmpty(Address.Session)) return null;
        Connection? bus = null;
        try
        {
            bus = new Connection(Address.Session!);
            await bus.ConnectAsync().ConfigureAwait(false);
            foreach (var (service, path, iface, release, signature, write) in new (string, string, string, string, string, BodyWriter)[]
            {
                ("org.freedesktop.ScreenSaver", "/org/freedesktop/ScreenSaver", "org.freedesktop.ScreenSaver", "UnInhibit", "ss",
                    (ref MessageWriter w) => { w.WriteString(AppName); w.WriteString(reason); }),
                // GNOME: app id, toplevel window (none), reason, 8 = idle.
                ("org.gnome.SessionManager", "/org/gnome/SessionManager", "org.gnome.SessionManager", "Uninhibit", "susu",
                    (ref MessageWriter w) => { w.WriteString(AppName); w.WriteUInt32(0); w.WriteString(reason); w.WriteUInt32(8); }),
            })
            {
                try
                {
                    var cookie = await CallAsync(bus, service, path, iface, "Inhibit", signature, write, read: true).ConfigureAwait(false);
                    _bus = bus;
                    _held = (service, path, iface, release, cookie);
                    return service;
                }
                catch (DBusException) { /* not offered here: the next one */ }
            }
        }
        catch (Exception) { /* no session bus */ }
        bus?.Dispose();
        return null;
    }

    /// <summary>Writes a call's arguments. By reference: MessageWriter is a struct, and a copy's writes are lost.</summary>
    private delegate void BodyWriter(ref MessageWriter writer);

    private static async Task<uint> CallAsync(Connection bus, string service, string path, string iface, string member,
        string signature, BodyWriter write, bool read = false)
    {
        MessageBuffer message;
        var writer = bus.GetMessageWriter();
        try
        {
            writer.WriteMethodCallHeader(destination: service, path: path, @interface: iface, member: member, signature: signature);
            write(ref writer);
            message = writer.CreateMessage();
        }
        finally { writer.Dispose(); }
        if (!read)
        {
            await bus.CallMethodAsync(message).ConfigureAwait(false);
            return 0;
        }
        return await bus.CallMethodAsync(message, static (Message m, object? _) => m.GetBodyReader().ReadUInt32(), null).ConfigureAwait(false);
    }

    private async Task<string?> TryXsetAsync()
    {
        // Plain X11 only: on Wayland xset reaches XWayland, not the desktop's own idle timer.
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY"))
            || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("WAYLAND_DISPLAY"))) return null;
        var query = await RunAsync("xset", ["q"]).ConfigureAwait(false);
        if (query == null || ParseXsetQuery(query) is not { } before) return null;
        _xset = before;
        foreach (var args in XsetOffArgs) await RunAsync("xset", args).ConfigureAwait(false);
        return "xset";
    }

    /// <summary>The screen saver's timeout and cycle (seconds) and whether DPMS was on, from <c>xset q</c>.</summary>
    public sealed record XsetState(int Timeout, int Cycle, bool DpmsEnabled);

    public static XsetState? ParseXsetQuery(string text)
    {
        var saver = Regex.Match(text, @"timeout:\s*(\d+)\s+cycle:\s*(\d+)");
        if (!saver.Success) return null;
        return new XsetState(int.Parse(saver.Groups[1].Value, CultureInfo.InvariantCulture),
            int.Parse(saver.Groups[2].Value, CultureInfo.InvariantCulture),
            text.Contains("DPMS is Enabled", StringComparison.Ordinal));
    }

    public static readonly IReadOnlyList<string[]> XsetOffArgs = [["s", "off"], ["-dpms"]];

    /// <summary>Puts back what <c>xset q</c> said before: the screen saver's times, and DPMS on or off.</summary>
    public static IReadOnlyList<string[]> XsetRestoreArgs(XsetState before) =>
    [
        ["s", before.Timeout.ToString(CultureInfo.InvariantCulture), before.Cycle.ToString(CultureInfo.InvariantCulture)],
        [before.DpmsEnabled ? "+dpms" : "-dpms"],
    ];

    /// <summary>Runs a short tool and returns its output, or null when it is missing or fails.</summary>
    private static async Task<string?> RunAsync(string tool, string[] args)
    {
        try
        {
            var psi = new ProcessStartInfo(tool) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
            foreach (var arg in args) psi.ArgumentList.Add(arg);
            using var process = Process.Start(psi);
            if (process == null) return null;
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var output = await process.StandardOutput.ReadToEndAsync(timeout.Token).ConfigureAwait(false);
            await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
            return process.ExitCode == 0 ? output : null;
        }
        catch (Exception) { return null; }
    }
}
