// SPDX-License-Identifier: GPL-2.0-only
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Documents;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Puts the launcher language on screen. The interface text is written in English in XAML and in code; this walks
/// every open window and swaps the text it finds for the translation (<see cref="Localizer.T"/>), keeping the English
/// original so switching back restores it. While a translation is on, a timer repeats the walk so text that code sets
/// later is translated too.
/// </summary>
public static class LocalizerScreen
{
    private sealed class Slot { public string? Original; public string? Shown; }
    private sealed class Entry { public readonly Slot[] Slots = { new(), new(), new(), new(), new() }; }

    private static readonly ConditionalWeakTable<object, Entry> Entries = new();
    private static DispatcherTimer? _timer;

    /// <summary>Hooks the screen to <see cref="Localizer.SetLanguage"/>. Called once at startup.</summary>
    public static void Attach()
    {
        Localizer.LanguageChanged -= OnLanguageChanged;
        Localizer.LanguageChanged += OnLanguageChanged;
    }

    private static void OnLanguageChanged()
    {
        ApplyAll();
        if (Localizer.Translating)
        {
            _timer ??= new DispatcherTimer(TimeSpan.FromMilliseconds(300), DispatcherPriority.Background, (_, _) => ApplyAll());
            _timer.Start();
        }
        else
        {
            _timer?.Stop();
        }
    }

    public static void ApplyAll()
    {
        if (Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop) return;
        foreach (var window in desktop.Windows.ToList())
            Apply(window);
    }

    /// <summary>Translates (or, in English, restores) the text under <paramref name="root"/>.</summary>
    public static void Apply(AvaloniaObject root)
    {
        try { Walk(root, new HashSet<AvaloniaObject>(ReferenceEqualityComparer.Instance)); }
        catch { /* the interface must never break over a translation */ }
    }

    private static void Walk(AvaloniaObject d, HashSet<AvaloniaObject> seen)
    {
        if (!seen.Add(d)) return;
        Handle(d);
        if (d is ILogical logical)
            foreach (var child in logical.LogicalChildren)
                if (child is AvaloniaObject c) Walk(c, seen);
        if (d is Visual visual)
            foreach (var child in visual.GetVisualChildren())
                Walk(child, seen);
        // Popups are not part of the visual tree of their owner while closed.
        if (d is Avalonia.Controls.Primitives.Popup { Child: { } popupChild }) Walk(popupChild, seen);
    }

    private static void Handle(AvaloniaObject d)
    {
        if (d is TextBlock tb)
        {
            if (tb.Inlines is { Count: > 0 } inlines)
            {
                foreach (var inline in inlines)
                    if (inline is Run run) { var r = Next(run, 0, run.Text); if (r != null) run.SetCurrentValue(Run.TextProperty, r); }
            }
            else if (tb.IsSet(TextBlock.TextProperty))
            {
                var t = Next(tb, 0, tb.Text);
                if (t != null) tb.SetCurrentValue(TextBlock.TextProperty, t);
            }
        }

        if (d is ComboBox combo)
        {
            foreach (var item in combo.Items)
            {
                if (item is not ComboBoxItem ci || ci.Content is not string itemText) continue;
                var itemTranslation = Next(ci, 1, itemText);
                if (itemTranslation != null) ci.SetCurrentValue(ContentControl.ContentProperty, itemTranslation);
            }
        }
        else if (d is ContentControl cc && cc.Content is string content)
        {
            var t = Next(cc, 1, content);
            if (t != null) cc.SetCurrentValue(ContentControl.ContentProperty, t);
        }
        if (d is HeaderedContentControl hc && hc.Header is string header)
        {
            var t = Next(hc, 3, header);
            if (t != null) hc.SetCurrentValue(HeaderedContentControl.HeaderProperty, t);
        }
        if (d is Window w && !string.IsNullOrEmpty(w.Title))
        {
            var t = Next(w, 4, w.Title);
            if (t != null) w.SetCurrentValue(Window.TitleProperty, t);
        }
        if (d is Control fe && ToolTip.GetTip(fe) is string tip)
        {
            var t = Next(fe, 2, tip);
            if (t != null) fe.SetCurrentValue(ToolTip.TipProperty, t);
        }
    }

    /// <summary>
    /// The text to show for one property, or null when it already shows it. A property is remembered by its English original;
    /// text that code changed since the last pass is a new original.
    /// </summary>
    private static string? Next(object owner, int slot, string? current)
    {
        if (string.IsNullOrEmpty(current)) return null;
        // Back in English: any text still in another language's translation goes back to its English original.
        if (!Localizer.Translating)
        {
            if (Entries.TryGetValue(owner, out var back) && back.Slots[slot].Original is { } original)
                return original == current ? null : original;
            var english = Localizer.ToEnglish(current);
            return english == current ? null : english;
        }
        if (!Entries.TryGetValue(owner, out var entry))
        {
            if (Localizer.T(current) == current) return null;
            entry = Entries.GetOrCreateValue(owner);
        }
        var s = entry.Slots[slot];
        if (s.Shown == null || current != s.Shown) s.Original = current;
        var target = Localizer.T(s.Original!);
        s.Shown = target;
        return target == current ? null : target;
    }
}
