// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace AmericasLauncher.Pages;

/// <summary>Library > Mods > Folders. Runner folder actions are handled by MainWindow.</summary>
public partial class FoldersPage : UserControl
{
    public FoldersPage()
    {
        InitializeComponent();
        // Three cards a row on a wide window, two on a medium one, one on a narrow one.
        ModsFoldersPanel.SizeChanged += (_, e) =>
        {
            var columns = e.NewSize.Width >= 1080 ? 3 : e.NewSize.Width >= 700 ? 2 : 1;
            if (ModsFoldersPanel.Columns != columns) ModsFoldersPanel.Columns = columns;
        };
    }

    private static MainWindow? Host => MainWindow.Current;

    private void CnfModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfModsOpen_Click(sender!, e);
    private void CnfCommunityModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.CnfCommunityModsOpen_Click(sender!, e);
    private void ModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsOpen_Click(sender!, e);
    private void ModsRefresh_Click(object? sender, RoutedEventArgs e) => Host?.ModsRefresh_Click(sender!, e);
    private void ModsVicOpen_Click(object? sender, RoutedEventArgs e) => Host?.ModsVicOpen_Click(sender!, e);
    private void ModsVicRefresh_Click(object? sender, RoutedEventArgs e) => Host?.ModsVicRefresh_Click(sender!, e);
    private void BogdyAddMod_Click(object? sender, RoutedEventArgs e) => Host?.BogdyAddMod_Click(sender, e);
    private void LocalModInstall_Click(object? sender, RoutedEventArgs e) => Host?.LocalModInstall_Click(sender, e);
    private void LocalModBuild_Click(object? sender, RoutedEventArgs e) => Host?.LocalModBuild_Click(sender, e);
    private void BogdyModsOpen_Click(object? sender, RoutedEventArgs e) => Host?.BogdyModsOpen_Click(sender, e);
    private void CopyPath_Click(object? sender, RoutedEventArgs e) => CopyPath(sender);

    /// <summary>
    /// The copy button inside a card's path box: copies the path beside it and shows a tick for a moment. The cards
    /// built in code (MainWindow.LocalMods.cs) use it too.
    /// </summary>
    internal static async void CopyPath(object? sender)
    {
        if (sender is not Button { Parent: Panel field } button || field.Children.OfType<TextBox>().FirstOrDefault() is not { } box) return;
        var text = box.Text ?? "";
        if (text.Length == 0 || TopLevel.GetTopLevel(button)?.Clipboard is not { } clipboard) return;
        try { await clipboard.SetTextAsync(text); }
        catch (Exception ex) when (ex is InvalidOperationException or System.Runtime.InteropServices.COMException) { return; }
        if (button.Content is not TextBlock glyph) return;
        glyph.Text = "";
        ToolTip.SetTip(button, "Copied");
        DispatcherTimer.RunOnce(() =>
        {
            glyph.Text = "";
            ToolTip.SetTip(button, "Copy the path");
        }, TimeSpan.FromSeconds(1.4));
    }
}
