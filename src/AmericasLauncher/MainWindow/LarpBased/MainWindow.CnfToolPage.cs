// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>Shared card layout for runner tools shown on the hidden runner settings page.</summary>
public partial class MainWindow
{
    internal void CnfToolDetailClose_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => CnfToolDetailPanel.IsVisible = false;

    private void ShowCnfToolPage(string title, string description, IEnumerable<Control> contents)
    {
        CnfToolDetailTitle.Text = Localizer.T(title);
        CnfToolDetailDescription.Text = Localizer.T(description);
        CnfToolDetailContent.Children.Clear();
        foreach (var control in contents) CnfToolDetailContent.Children.Add(control);
        CnfToolDetailPanel.IsVisible = true;
        CnfToolDetailPanel.BringIntoView();
    }

    private static Border CnfToolOptionCard(Control content) => new()
    {
        Background = new SolidColorBrush(Color.Parse("#18131E")),
        BorderBrush = new SolidColorBrush(Color.Parse("#39253E")),
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(10),
        Padding = new Thickness(12, 9),
        Child = content,
    };

    private static Button CnfToolActionButton(string label, bool primary = false) => new()
    {
        Content = label,
        Theme = Dialogs.Theme(primary ? "PatriotBlueButton" : "SecondaryButton"),
        Padding = new Thickness(16, 7),
    };
}
