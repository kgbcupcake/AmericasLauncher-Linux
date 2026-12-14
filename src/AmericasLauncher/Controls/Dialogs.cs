// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using AmericasLauncher.Services;

namespace AmericasLauncher;

// The message box kinds the WPF launcher used, so the call sites stay the same (with await).
public enum MessageBoxButton { OK, OKCancel, YesNo, YesNoCancel }
public enum MessageBoxImage { None, Information, Warning, Error, Question }
public enum MessageBoxResult { None, OK, Cancel, Yes, No }

/// <summary>A message box in the launcher's colours, with the text and title in the launcher language.</summary>
public static class LocBox
{
    public static Task<MessageBoxResult> Show(string text, string caption, MessageBoxButton button, MessageBoxImage icon) =>
        Show(MainOwner(), text, caption, button, icon);

    public static async Task<MessageBoxResult> Show(Window? owner, string text, string caption, MessageBoxButton button, MessageBoxImage icon)
    {
        var result = button switch
        {
            MessageBoxButton.OKCancel => MessageBoxResult.Cancel,
            MessageBoxButton.YesNo => MessageBoxResult.No,
            MessageBoxButton.YesNoCancel => MessageBoxResult.Cancel,
            _ => MessageBoxResult.OK
        };
        var win = Dialogs.NewWindow(Localizer.T(caption), 460, 0);
        win.SizeToContent = SizeToContent.Height;

        var (glyph, color) = icon switch
        {
            MessageBoxImage.Error => ("✕", "#EF4444"),
            MessageBoxImage.Warning => ("!", "#EAB308"),
            MessageBoxImage.Question => ("?", "#3B82F6"),
            MessageBoxImage.Information => ("i", "#3B82F6"),
            _ => ("", "#CBD5E1")
        };
        var body = new DockPanel();
        if (glyph.Length > 0)
        {
            var mark = new Border
            {
                Width = 30, Height = 30, CornerRadius = new CornerRadius(15), Background = Dialogs.Hex(color),
                Margin = new Thickness(0, 0, 14, 0), VerticalAlignment = VerticalAlignment.Top,
                Child = new TextBlock
                {
                    Text = glyph, FontWeight = FontWeight.Bold, Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
                }
            };
            DockPanel.SetDock(mark, Dock.Left);
            body.Children.Add(mark);
        }
        body.Children.Add(new SelectableTextBlock
        {
            Text = Localizer.T(text), TextWrapping = TextWrapping.Wrap, FontSize = 13, Foreground = Dialogs.Hex("#E2E8F0")
        });

        Button Make(string label, MessageBoxResult value, bool primary)
        {
            var b = Dialogs.NewButton(Localizer.T(label), primary);
            b.Margin = new Thickness(8, 0, 0, 0);
            b.Click += (_, _) => { result = value; win.Close(); };
            return b;
        }
        var buttons = button switch
        {
            MessageBoxButton.OKCancel => new[] { Make("OK", MessageBoxResult.OK, true), Make("Cancel", MessageBoxResult.Cancel, false) },
            MessageBoxButton.YesNo => [Make("Yes", MessageBoxResult.Yes, true), Make("No", MessageBoxResult.No, false)],
            MessageBoxButton.YesNoCancel => [Make("Yes", MessageBoxResult.Yes, true), Make("No", MessageBoxResult.No, false), Make("Cancel", MessageBoxResult.Cancel, false)],
            _ => [Make("OK", MessageBoxResult.OK, true)]
        };
        win.Content = Dialogs.Layout([body], buttons);
        win.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) win.Close();
            else if (e.Key == Key.Enter) { result = button is MessageBoxButton.YesNo or MessageBoxButton.YesNoCancel ? MessageBoxResult.Yes : MessageBoxResult.OK; win.Close(); }
        };
        await Dialogs.ShowAsync(win, owner);
        return result;
    }

    internal static Window? MainOwner() =>
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
}

/// <summary>Small windows and pickers shared by the pages.</summary>
public static class Dialogs
{
    /// <summary>
    /// A brush for <paramref name="hex"/>. The launcher's old slate/blue colours are mapped onto the HQ palette
    /// (Theme/Colors.axaml), so code that still names them draws in the new look; other colours pass through.
    /// </summary>
    public static IBrush Hex(string hex)
    {
        var key = hex.ToUpperInvariant();
        if (key == "#E0212838" && Application.Current?.FindResource("CardBrush") is IBrush card) return card;
        return SolidColorBrush.Parse(Palette.TryGetValue(key, out var mapped) ? mapped : hex);
    }

    private static readonly Dictionary<string, string> Palette = Build(
        ("#F8FAFC #FFFFFF #F1F5F9", "#f4f4f8"),
        ("#E2E8F0 #CBD5E1", "#e0e0e0"),
        ("#94A3B8", "#b3a3b8"),
        ("#64748B #475569", "#6b6b7b"),
        ("#191E29", "#0f0a16"),
        ("#141822", "#120c1a"), ("#EB141822", "#e6120c1a"),
        ("#0F131C #131823 #141923 #161C28 #101B33", "#0c0812"),
        ("#212838 #273044 #24304A", "#1b1226"),
        ("#1A2030 #182030", "#171020"),
        ("#1E293B #232B3B #2A3448 #2A3550", "#1f1529"),
        ("#2D374D #33405A", "#2c1f3a"),
        ("#2E3A52", "#24ff3d8b"),
        ("#252E42 #273145 #2B364D #2F3B52", "#2a1d38"),
        ("#3B4963 #475B80", "#3b2a4d"),
        ("#2563EB #3B82F6 #1D4ED8 #1E40AF #60A5FA #93C5FD #DBEAFE", "#e0367c"),
        ("#1E3A8A", "#22ff3d8b"),
        ("#FBBF24 #F59E0B #EAB308 #FACC15", "#ffc93c"),
        ("#B91C1C #DC2626 #EF4444", "#ff4d5e"), ("#FCA5A5", "#ff8f9a"),
        ("#450A0A #3B1D1D", "#1fff4d5e"),
        ("#16A34A #22C55E #4ADE80", "#2ef2c4"), ("#166534", "#662ef2c4"), ("#86EFAC", "#8ff8de"),
        ("#0F2A1D #14251C", "#1a2ef2c4"));

    private static Dictionary<string, string> Build(params (string From, string To)[] rows)
    {
        var map = new Dictionary<string, string>();
        foreach (var (from, to) in rows)
            foreach (var h in from.Split(' ')) map[h] = to;
        return map;
    }

    public static Window NewWindow(string title, double width, double height)
    {
        var win = new Window
        {
            Title = title, Width = width, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Hex("#191E29"), Foreground = Hex("#F8FAFC"), ShowInTaskbar = false, CanResize = true
        };
        if (height > 0) win.Height = height;
        win.Opened += (_, _) => LocalizerScreen.Apply(win);   // the launcher language
        return win;
    }

    public static Button NewButton(string content, bool primary) => new()
    {
        Content = content,
        Theme = Theme(primary ? "PatriotBlueButton" : "SecondaryButton"),
        Padding = new Thickness(primary ? 22 : 18, 8, primary ? 22 : 18, 8)
    };

    public static ControlTheme? Theme(string key) =>
        Application.Current?.FindResource(key) as ControlTheme;

    public static Control Layout(IEnumerable<Control> body, params Button[] buttons)
    {
        var grid = new Grid { Margin = new Thickness(20), RowDefinitions = new RowDefinitions("*,Auto") };
        var stack = new StackPanel();
        foreach (var e in body) stack.Children.Add(e);
        grid.Children.Add(stack);
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, 0, 0) };
        foreach (var b in buttons) bar.Children.Add(b);
        Grid.SetRow(bar, 1);
        grid.Children.Add(bar);
        return grid;
    }

    /// <summary>Shows <paramref name="win"/> modal over <paramref name="owner"/> (or on its own when there is no window yet).</summary>
    public static Task ShowAsync(Window win, Window? owner)
    {
        owner ??= LocBox.MainOwner();
        if (owner is { IsVisible: true }) return win.ShowDialog(owner);
        var done = new TaskCompletionSource();
        win.Closed += (_, _) => done.TrySetResult();
        win.Show();
        return done.Task;
    }

    /// <summary>A folder picked by the user, or null.</summary>
    public static async Task<string?> PickFolderAsync(TopLevel owner, string title, string? start = null)
    {
        var options = new FolderPickerOpenOptions { Title = Localizer.T(title), AllowMultiple = false };
        if (!string.IsNullOrWhiteSpace(start) && Directory.Exists(start))
            options.SuggestedStartLocation = await owner.StorageProvider.TryGetFolderFromPathAsync(start);
        var picked = await owner.StorageProvider.OpenFolderPickerAsync(options);
        return picked.Count > 0 ? picked[0].TryGetLocalPath() : null;
    }

    /// <summary>A file picked by the user, or null. <paramref name="patterns"/>: e.g. ["*.exe"].</summary>
    public static async Task<string?> PickFileAsync(TopLevel owner, string title, string filterName, string[] patterns, string? start = null)
    {
        var options = new FilePickerOpenOptions
        {
            Title = Localizer.T(title), AllowMultiple = false,
            FileTypeFilter = [new FilePickerFileType(filterName) { Patterns = patterns }, FilePickerFileTypes.All]
        };
        if (!string.IsNullOrWhiteSpace(start) && Directory.Exists(start))
            options.SuggestedStartLocation = await owner.StorageProvider.TryGetFolderFromPathAsync(start);
        var picked = await owner.StorageProvider.OpenFilePickerAsync(options);
        return picked.Count > 0 ? picked[0].TryGetLocalPath() : null;
    }
}
