// SPDX-License-Identifier: GPL-2.0-only
using AmericasLauncher.Services;

namespace AmericasLauncher.Core.Tests;

/// <summary>Hand-installed mods borrow catalog art only on an exact name match.</summary>
public sealed class LocalModImagesTests
{
    private static PortwatchMod Pw(string id, string name, string image = "", string avatar = "") =>
        new(id, name, "a/b", "github.com", "fun", [], "", image, avatar, "", 0, 0, DateTimeOffset.Now, []);

    private static Gta6ModsItem G6(int id, string name, string slug, string image) =>
        new(id, name, slug, "someone", image, "Scripts", DateTimeOffset.Now);

    [Fact]
    public void MatchesGta6ModsByNameIgnoringCaseAndPunctuation() =>
        Assert.Equal("https://x/phone.jpg",
            LocalModImages.Find("phone_kit", null, [G6(1, "Phone Kit", "phone-kit-v2", "https://x/phone.jpg")]));

    [Fact]
    public void MatchesSlugAndIgnoresFileExtension() =>
        Assert.Equal("https://x/rpc.jpg",
            LocalModImages.Find("discord_rpc.asi", null, [G6(1, "Discord Rich Presence", "discord-rpc", "https://x/rpc.jpg")]));

    [Fact]
    public void PortwatchArtWinsOverGta6Mods() =>
        Assert.Equal("https://pw/avatar.png",
            LocalModImages.Find("Homestead", [Pw("homestead", "Homestead", avatar: "https://pw/avatar.png")],
                [G6(1, "Homestead", "homestead", "https://x/h.jpg")]));

    [Fact]
    public void PartialNamesDoNotMatch() =>
        Assert.Null(LocalModImages.Find("phone", null, [G6(1, "Phone Kit", "phone-kit", "https://x/phone.jpg")]));

    [Fact]
    public void AmbiguousMatchesGetNoArt() =>
        Assert.Null(LocalModImages.Find("garage", null,
            [G6(1, "Garage", "garage", "https://x/1.jpg"), G6(2, "GARAGE!", "garage-2", "https://x/2.jpg")]));

    [Fact]
    public void ShortNamesGetNoArt() =>
        Assert.Null(LocalModImages.Find("fps", null, [G6(1, "FPS", "fps", "https://x/fps.jpg")]));

    [Theory]
    [InlineData("vise-mnk"), InlineData("vise-textures"), InlineData("VISE_VFS")]
    public void ViseBundledPluginsUseTheViseBanner(string name) =>
        Assert.True(LocalModImages.Known(name)?.ViseBanner);

    [Fact]
    public void DiscordRpcIsViscord()
    {
        Assert.Equal("viscord-discord-rich-presence", LocalModImages.Known("discord_rpc")?.Gta6Slug);
        Assert.Equal("https://x/viscord.jpg", LocalModImages.Gta6Image("viscord-discord-rich-presence",
            [G6(10052, "Viscord – Discord Rich Presence", "viscord-discord-rich-presence", "https://x/viscord.jpg")]));
    }

    [Theory]
    [InlineData("phone-kit"), InlineData("phone_kit_runtime")]
    public void PhoneKitGetsThePhoneIcon(string name) =>
        Assert.Equal(LocalModImages.PhoneGlyph, LocalModImages.Known(name)?.Glyph);

    [Fact]
    public void UnknownFilesGetAScriptOrPluginIcon()
    {
        Assert.Null(LocalModImages.Known("drug_cook"));
        Assert.Equal(LocalModImages.ScriptGlyph, LocalModImages.FallbackGlyph(["/m/scripts/drug_cook.luau"]));
        Assert.Equal(LocalModImages.ScriptGlyph, LocalModImages.FallbackGlyph(["/m/scripts/x.luau" + PortwatchModSwitches.DisabledSuffix]));
        Assert.Equal(LocalModImages.PluginGlyph, LocalModImages.FallbackGlyph(["/m/plugins/drug-inv.asi"]));
    }
}
