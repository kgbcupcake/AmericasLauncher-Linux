// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher.Pages;

public partial class PresetPage : UserControl
{
    public PresetPage() => InitializeComponent();
    private static MainWindow? Host => MainWindow.Current;
    private void Console_Changed(object? sender, SelectionChangedEventArgs e) => Host?.PresetConsoleChanged();
    private void Resolution_Changed(object? sender, SelectionChangedEventArgs e) => Host?.PresetResolutionChanged();
    private void Gpu_Changed(object? sender, SelectionChangedEventArgs e) => Host?.PresetGpuChanged();
    private void EveryRunner_Changed(object? sender, RoutedEventArgs e) => Host?.PresetEveryRunnerChanged();
    private void Default_Click(object? sender, RoutedEventArgs e) => Host?.PresetDefault_Click();
}
