// SPDX-License-Identifier: GPL-2.0-only
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AmericasLauncher;

/// <summary>
/// The sidebar's sections (Play, Multiplayer, Library, More) fold: clicking a heading hides or shows the pages under it,
/// and the chevron beside it turns. Which ones are folded is kept in the config (FoldedNavSections), so the sidebar opens
/// the way it was left. A page opened from elsewhere (a link on another page, AMERICAS_PAGE) unfolds its section.
/// </summary>
public partial class MainWindow
{
    private (string Id, StackPanel Items, TextBlock Chevron)[] NavSections =>
    [
        ("play", NavPlayItems, NavPlayChevron),
        ("multiplayer", NavMultiplayerItems, NavMultiplayerChevron),
        ("library", NavLibraryItems, NavLibraryChevron),
        ("more", NavMoreItems, NavMoreChevron),
    ];

    private bool IsNavSectionFolded(string id) => _config.FoldedNavSections.Contains(id, StringComparer.OrdinalIgnoreCase);

    /// <summary>Shows each section open or folded, as the config has it.</summary>
    private void ApplyNavSections()
    {
        foreach (var (id, items, chevron) in NavSections)
        {
            var folded = IsNavSectionFolded(id);
            items.IsVisible = !folded;
            chevron.Classes.Set("Folded", folded);
        }
    }

    private void SetNavSectionFolded(string id, bool folded)
    {
        if (IsNavSectionFolded(id) == folded) return;
        _config.FoldedNavSections.RemoveAll(x => string.Equals(x, id, StringComparison.OrdinalIgnoreCase));
        if (folded) _config.FoldedNavSections.Add(id);
        _configService.Save(_config);
        ApplyNavSections();
    }

    internal void NavSection_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string id }) SetNavSectionFolded(id, !IsNavSectionFolded(id));
    }

    /// <summary>Unfolds the section that holds <paramref name="button"/>, if it is folded.</summary>
    private void UnfoldNavSectionOf(RadioButton button)
    {
        foreach (var (id, items, _) in NavSections)
            if (items.Children.Contains(button))
            {
                SetNavSectionFolded(id, false);
                return;
            }
    }
}
