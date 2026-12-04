// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Platform;

/// <summary>
/// Some of the addresses the launcher opens come from the internet (the port list, a release's page, a runner's
/// repository). Handing one to the system as it is would also open a file, a program or another app's link, so only
/// http and https addresses are opened.
/// </summary>
public static class WebLink
{
    public static bool IsWeb(string? url) =>
        Uri.TryCreate(url?.Trim(), UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp) && uri.Host.Length > 0;
}
