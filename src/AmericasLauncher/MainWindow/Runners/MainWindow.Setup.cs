// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using AmericasLauncher.Platform;
using System.IO;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    // ---- Custom Runners: rename (Launch page, pencil on the card) -----------------------------------------------

    private void ApplyCustomRunnerNames()
    {
        foreach (var p in _profiles.Where(p => p.IsCustom))
            if (_config.CustomRunnerNames.TryGetValue(p.Id, out var name) && !string.IsNullOrWhiteSpace(name))
                p.Name = name;
    }

    internal async void RenameRunner_Click(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;   // not a click on the card
        if (sender is not Button { Tag: RunnerProfile profile } || !profile.IsCustom) return;
        var name = await AskText("Rename runner", "Name for this Custom Runner:", profile.Name);
        if (name == null) return;
        name = name.Trim();
        if (name.Length == 0) return;
        if (name.Length > 40) name = name[..40];
        profile.Name = name;
        _config.CustomRunnerNames[profile.Id] = name;
        _configService.Save(_config);
        ApplyPlayLock();
    }

    /// <summary>A small window in the launcher's colours with one text box. Null when cancelled.</summary>
    private async Task<string?> AskText(string title, string label, string initial)
    {
        var box = new TextBox
        {
            Text = initial, Background = Hex("#131823"), Foreground = Hex("#F8FAFC"), CaretBrush = Hex("#F8FAFC"),
            BorderBrush = Hex("#2E3A52"), Padding = new Thickness(10, 8, 10, 8), FontSize = 13, MaxLength = 40
        };
        string? result = null;
        var win = NewDialog(title, 420, 190);
        var ok = new Button { Content = "OK", Theme = Dialogs.Theme("PatriotBlueButton"), Padding = new Thickness(22, 8, 22, 8), IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Cancel", Theme = Dialogs.Theme("SecondaryButton"), Padding = new Thickness(18, 8, 18, 8), IsCancel = true };
        ok.Click += (_, _) => { result = box.Text; win.Close(); };
        cancel.Click += (_, _) => win.Close();
        win.Content = DialogLayout(new Control[] { Txt(label), box }, ok, cancel);
        win.Opened += (_, _) => { box.Focus(); box.SelectAll(); };
        await Dialogs.ShowAsync(win, this);
        return result;
    }

    private static IBrush Hex(string hex) => Dialogs.Hex(hex);

    private static TextBlock Txt(string text, double size = 13, string color = "#CBD5E1") => new()
    {
        Text = text, FontSize = size, Foreground = Hex(color), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8)
    };

    private static Window NewDialog(string title, double width, double height) => Dialogs.NewWindow(title, width, height);

    private static Control DialogLayout(IEnumerable<Control> body, params Button[] buttons) => Dialogs.Layout(body, buttons);
}
