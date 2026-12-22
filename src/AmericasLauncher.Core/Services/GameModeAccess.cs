// SPDX-License-Identifier: GPL-2.0-only
using System.IO;
using System.Text.RegularExpressions;

namespace AmericasLauncher.Services;

/// <summary>
/// Whether GameMode may switch the CPU to its performance governor, and the polkit rule that lets it. GameMode does it
/// through helpers that polkit lets only the gamemode group run without a password (GameMode's own rule). Outside that
/// group every start was refused ("Not authorized", "Failed to update cpu governor policy" in the system log), and the
/// game ran on the powersave governor. Joining the group only counts after logging in again; a rule for the user by name
/// counts at once, as polkit reads its rules at every request.
/// </summary>
public static partial class GameModeAccess
{
    /// <summary>The helper that sets the CPU governor: what is asked of polkit.</summary>
    public const string GovernorAction = "com.feralinteractive.GameMode.governor-helper";

    public const string RuleFile = "/etc/polkit-1/rules.d/50-americas-launcher-gamemode.rules";

    /// <summary>
    /// Whether polkit lets this process run GameMode's governor helper without a password (pkcheck's answer: 0 allowed,
    /// 1 not); null when it could not be asked.
    /// </summary>
    public static async Task<bool?> AllowedAsync(CancellationToken ct = default)
    {
        if (Platform.LinuxPlatform.FindTool("pkcheck") is not { } pkcheck) return null;
        try
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct);
            limit.CancelAfter(TimeSpan.FromSeconds(10));
            var code = await ProcessRunner.RunAsync(pkcheck,
                $"--action-id {GovernorAction} --process {Environment.ProcessId}", null, _ => { }, limit.Token);
            return code switch { 0 => true, 1 => false, _ => null };
        }
        catch (Exception e) when (e is OperationCanceledException or IOException or System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            ct.ThrowIfCancellationRequested();
            return null;
        }
    }

    /// <summary>A user name that can go into the rule as it is (letters, digits, . _ -), or null.</summary>
    public static string? SafeUser(string user) => UserName().IsMatch(user) ? user : null;

    [GeneratedRegex("^[a-z_][a-z0-9_.-]{0,31}$")]
    private static partial Regex UserName();

    /// <summary>The rule: GameMode's helpers, for this user only, without a password.</summary>
    public static string Rule(string user) =>
        "/* Americas Launcher: let GameMode switch the CPU governor for " + user + " (no group or new login needed). */\n" +
        "polkit.addRule(function (action, subject) {\n" +
        "    if (action.id.indexOf(\"com.feralinteractive.GameMode.\") == 0 && subject.user == \"" + user + "\") {\n" +
        "        return polkit.Result.YES;\n" +
        "    }\n" +
        "});\n";

    /// <summary>
    /// Installs <see cref="Rule"/> as <see cref="RuleFile"/> through pkexec, which asks for the password in the
    /// desktop's own prompt. True when polkit then allows GameMode.
    /// </summary>
    public static async Task<bool> InstallRuleAsync(Action<string> log, CancellationToken ct = default)
    {
        if (SafeUser(Environment.UserName) is not { } user)
        {
            log("[!!] The user name has characters a polkit rule should not hold; the rule was not written.");
            return false;
        }
        if (Platform.LinuxPlatform.FindTool("pkexec") is not { } pkexec || Platform.LinuxPlatform.FindTool("install") is not { } install)
        {
            log("[!!] pkexec or install was not found, so the rule could not be written.");
            return false;
        }
        var staged = Path.Combine(Path.GetTempPath(), $"americas-gamemode-{Guid.NewGuid():N}.rules");
        try
        {
            await File.WriteAllTextAsync(staged, Rule(user), ct);
            var code = await ProcessRunner.RunAsync(pkexec, $"\"{install}\" -m 0644 \"{staged}\" {RuleFile}", null, log, ct);
            if (code != 0)
            {
                log(code is 126 or 127 ? "The password prompt was closed; nothing was changed." : $"[!!] pkexec ended with code {code}.");
                return false;
            }
        }
        finally
        {
            try { File.Delete(staged); } catch (IOException) { }
        }
        // polkit loads a new rule a moment after the file is written: asked at once, it still said no.
        for (var attempt = 0; attempt < 12; attempt++)
        {
            if (await AllowedAsync(ct) == true) return true;
            await Task.Delay(TimeSpan.FromMilliseconds(250), ct);
        }
        return false;
    }
}
