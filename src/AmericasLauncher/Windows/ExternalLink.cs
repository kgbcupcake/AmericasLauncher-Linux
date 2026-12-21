// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Controls;
using AmericasLauncher.Platform;
using AmericasLauncher.Services;

namespace AmericasLauncher;

/// <summary>A web page opens outside the launcher, so the player sees the address and agrees first.</summary>
internal static class ExternalLink
{
    public static async void Open(string url)
    {
        var question = Localizer.T("This page is outside the launcher and opens in your web browser:") + "\n\n" + url
            + "\n\n" + Localizer.T("Open it?");
        if (await LocBox.Show(question, "Open in browser", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try { Platforms.Current.OpenUrl(url); }
        catch (Exception ex) { await LocBox.Show("Could not open browser: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
}
