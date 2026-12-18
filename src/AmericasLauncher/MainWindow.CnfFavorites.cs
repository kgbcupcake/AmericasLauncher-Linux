// SPDX-License-Identifier: GPL-2.0-only
using Avalonia;
using Avalonia.Controls;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>
/// Favourites on the Larp Based page (upstream v3.4.5): a star on each runner row, and starred rows go to the top of the
/// list, each group in its page order. Kept in AppConfig.FavoriteRunnerIds under the ids upstream uses for these runners.
/// </summary>
public partial class MainWindow
{
    private readonly Dictionary<string, Button> _cnfStars = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The runner rows in their page order, with the id each one is starred under.</summary>
    private (Border Card, string Id)[] CnfFavoriteCards() =>
    [
        (CnfCardVodka, "vodka"),
        (CnfCardVodkaRdna, "vodka-rdna"),
        (CnfCardCommunity, "cnf:community"),
        (CnfCardMiniXs, "cnf:minixs"),
        (CnfCardGimzzy, "cnf:gimzzy"),
        (CnfCardBogdy, "victory-bogdy"),
        (CnfCardLmb, "cnf:lmb"),
        (CnfCardOriginal, "cnf:original"),
    ];

    private bool IsCnfFavorite(string id) => _config.FavoriteRunnerIds.Contains(id, StringComparer.OrdinalIgnoreCase);

    /// <summary>Adds the stars once, then shows each star's state and puts the starred rows first.</summary>
    private void ApplyCnfFavorites()
    {
        if (_config == null || CnfCardVodka == null) return;
        var cards = CnfFavoriteCards().Where(c => c.Card != null).ToArray();
        if (_cnfStars.Count == 0)
            foreach (var (card, id) in cards)
            {
                if (card.Child is not Grid grid) continue;
                var star = new Button { Tag = id, Margin = new Thickness(0, -4, -4, 0) };
                star.Classes.Add("LarpStar");
                Grid.SetColumnSpan(star, Math.Max(1, grid.ColumnDefinitions.Count));
                // Click (mouse or keyboard) stars it; its Tapped is handled here, so the row under it is not opened as well.
                star.Click += (_, _) => ToggleCnfFavorite(id);
                star.Tapped += (_, e) => e.Handled = true;
                grid.Children.Add(star);
                _cnfStars[id] = star;
            }
        foreach (var (_, id) in cards)
        {
            if (!_cnfStars.TryGetValue(id, out var star)) continue;
            var fav = IsCnfFavorite(id);
            star.Content = fav ? "★" : "☆";
            star.Classes.Set("Fav", fav);
            ToolTip.SetTip(star, Localizer.T(fav ? "Remove from favourites" : "Add to favourites"));
            Avalonia.Automation.AutomationProperties.SetName(star, Localizer.T("Favourite"));
        }
        ReorderCnfCards(cards);
    }

    /// <summary>Starred rows first, each group in its page order. The rows keep the places the list gives them.</summary>
    private void ReorderCnfCards((Border Card, string Id)[] cards)
    {
        if (cards.Length == 0 || cards[0].Card.Parent is not Panel list) return;
        var slots = cards.Select(c => list.Children.IndexOf(c.Card)).Where(i => i >= 0).Order().ToList();
        if (slots.Count != cards.Length) return;
        var order = cards.Where(c => IsCnfFavorite(c.Id)).Concat(cards.Where(c => !IsCnfFavorite(c.Id))).Select(c => c.Card).ToList();
        for (var i = 0; i < order.Count; i++)
        {
            if (ReferenceEquals(list.Children[slots[i]], order[i])) continue;
            list.Children.Remove(order[i]);
            list.Children.Insert(slots[i], order[i]);
        }
    }

    private void ToggleCnfFavorite(string id)
    {
        var now = !IsCnfFavorite(id);
        _config.FavoriteRunnerIds.RemoveAll(x => string.Equals(x, id, StringComparison.OrdinalIgnoreCase));
        if (now) _config.FavoriteRunnerIds.Add(id);
        _configService.Save(_config);
        ApplyCnfFavorites();
    }
}
