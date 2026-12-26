using AmericasLauncher.Platform;

namespace AmericasLauncher.Core.Tests;

public class WebLinkTests
{
    [Theory]
    [InlineData("https://github.com/kgbcupcake/AmericasLauncher-Linux/releases")]
    [InlineData("http://example.org/a?b=c")]
    [InlineData("  https://example.org  ")]
    public void WebAddressesAreOpened(string url) => Assert.True(WebLink.IsWeb(url));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("file:///etc/passwd")]
    [InlineData("/usr/bin/xterm")]
    [InlineData("C:\\Windows\\System32\\calc.exe")]
    [InlineData("calc.exe")]
    [InlineData("javascript:alert(1)")]
    [InlineData("steam://run/1")]
    [InlineData("smb://host/share/a.exe")]
    [InlineData("https://")]
    public void AnythingElseIsNot(string? url) => Assert.False(WebLink.IsWeb(url));
}
