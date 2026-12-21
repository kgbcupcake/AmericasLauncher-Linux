// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using AmericasLauncher.Models;
using AmericasLauncher.Services;

namespace AmericasLauncher;

public partial class MainWindow
{
    /// <summary>Shows known update results without starting downloads or additional network checks.</summary>
    private void RefreshHomeUpdates()
    {
        if (HomeView?.HomeUpdatesPanel is not { } panel) return;
        panel.Children.Clear();
        void Add(string name, string detail, string page)
        {
            var content = new StackPanel { Spacing = 3 };
            content.Children.Add(new TextBlock { Text = name + "  ↗", FontWeight = Avalonia.Media.FontWeight.SemiBold, Foreground = ThemeBrush("TextBrightBrush"), FontSize = 13 });
            content.Children.Add(new TextBlock { Text = detail, Foreground = ThemeBrush("TextDimBrush"), FontSize = 12, TextWrapping = Avalonia.Media.TextWrapping.Wrap });
            var button = new Button { Content = content, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(10, 8) };
            button.Classes.Add("Shortcut");
            button.Click += (_, _) => OpenPage(page);
            panel.Children.Add(button);
        }
        foreach (var (key, name, installed) in ReleaseRunners())
        {
            if (!ReleaseTags.CanCompare(installed) || NewerRelease(key, installed) is not { } latest) continue;
            var page = key switch { DarnerReleaseKey => "NvidiaNavButton", FoxHoundReleaseKey => "FoxHoundNavButton", _ => "CnfNavButton" };
            Add(name, $"Runner · {installed} → {latest}", page);
        }
        foreach (var runner in (_launchProfiles ?? []).Where(p => p.HealthState == RunnerHealthState.UpdateAvailable && RunnerInstalled(p)))
            Add(runner.Name, "Runner · source update or build available", "LaunchNavButton");
        if (_modUpdaters is not null)
            foreach (var (mod, from, latest) in ModsBehind())
                Add(mod.Name, $"Mod · {string.Join(", ", from)} → {latest}", "InstalledModsNavButton");
        HomeView.HomeUpdatesEmptyText.IsVisible = panel.Children.Count == 0;
    }
}
