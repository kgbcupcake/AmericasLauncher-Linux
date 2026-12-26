// SPDX-License-Identifier: GPL-2.0-only
using System.Text;
using System.Text.Json;
using AmericasLauncher.Models;
using AmericasLauncher.Services;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// The launcher's own Stable / Release candidate update channel: version order, which release each channel takes from
/// GitHub's answers, signatures for release candidates, the version a release-candidate build reports, and settings.
/// </summary>
public sealed class LauncherReleaseChannelTests
{
    // ---- Version order ----------------------------------------------------------------------------------------------

    [Fact]
    public void Release_candidates_sort_numerically_and_before_their_final_release()
    {
        string[] ordered = ["2.2.17", "2.2.18-rc.1", "2.2.18-rc.2", "2.2.18-rc.10", "2.2.18", "2.2.19-rc.1", "2.2.19", "2.3.0-rc.1", "10.0.0"];
        for (var i = 0; i < ordered.Length - 1; i++)
        {
            Assert.True(LauncherUpdateService.IsNewer(ordered[i + 1], ordered[i]), $"{ordered[i + 1]} > {ordered[i]}");
            Assert.False(LauncherUpdateService.IsNewer(ordered[i], ordered[i + 1]), $"{ordered[i]} < {ordered[i + 1]}");
        }
    }

    [Theory]
    [InlineData("v2.2.18", "2.2.18", false)]
    [InlineData("v2.2.18-rc.1", "2.2.18", 1)]
    [InlineData("V2.2.18-RC.3", "2.2.18", 3)]
    [InlineData("2.2.18-rc.1+af888cb", "2.2.18", 1)]   // build metadata does not count
    [InlineData("2.2.18.0", "2.2.18", null)]           // an assembly's 4-part version
    public void Launcher_versions_parse(string text, string number, object? rc)
    {
        Assert.True(LauncherVersion.TryParse(text, out var version));
        Assert.Equal(Version.Parse(number), version.Number);
        Assert.Equal(rc is int n ? n : null, version.ReleaseCandidate);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("latest")]
    [InlineData("v2.2.18-beta.1")]
    [InlineData("v2.2.18-alpha")]
    [InlineData("v2.2.18-rc")]
    [InlineData("v2.2.18-rc.x")]
    [InlineData("v2.2.18-linux.4")]
    [InlineData("v2")]
    public void Other_tags_are_not_launcher_versions(string? text)
    {
        Assert.False(LauncherVersion.TryParse(text, out _));
        Assert.Null(LauncherUpdateService.IsNewer(text, "2.2.17"));
    }

    [Fact]
    public void Build_metadata_does_not_change_order() =>
        Assert.False(LauncherUpdateService.IsNewer("2.2.18-rc.1+bbbb", "2.2.18-rc.1+aaaa"));

    // ---- The version a build reports ------------------------------------------------------------------------------

    [Fact]
    public void A_release_candidate_build_reports_its_rc_number_not_the_assembly_version()
    {
        // What dotnet writes for -p:Version=2.2.18-rc.1: assembly version 2.2.18.0, informational version with the suffix.
        Assert.Equal("2.2.18-rc.1", LauncherUpdateService.CurrentVersionFrom("2.2.18-rc.1+af888cb53dab", new Version(2, 2, 18, 0)));
        Assert.Equal("2.2.17", LauncherUpdateService.CurrentVersionFrom("2.2.17+af888cb53dab", new Version(2, 2, 17, 0)));
        Assert.Equal("2.2.17", LauncherUpdateService.CurrentVersionFrom(null, new Version(2, 2, 17, 0)));
        Assert.Equal("2.2.17", LauncherUpdateService.CurrentVersionFrom("garbage", new Version(2, 2, 17, 0)));
        Assert.Equal("0.0.0", LauncherUpdateService.CurrentVersionFrom(null, null));
    }

    // ---- Which release each channel takes ---------------------------------------------------------------------------

    private static JsonElement Releases(params (string Tag, bool Prerelease, bool Draft)[] releases) =>
        JsonSerializer.SerializeToElement(releases.Select(r => new { tag_name = r.Tag, prerelease = r.Prerelease, draft = r.Draft }));

    private static string? Picked(JsonElement releases, bool rc) =>
        LauncherUpdateService.PickRelease(releases, rc) is { } r ? r.GetProperty("tag_name").GetString() : null;

    [Fact]
    public void Stable_never_takes_a_release_candidate_a_draft_or_another_prerelease()
    {
        var list = Releases(("v2.2.19-rc.1", true, false), ("v2.2.20", false, true), ("v2.2.19-beta.1", true, false),
            ("v2.2.21", true, false), ("v2.2.18", false, false), ("v2.2.17", false, false));
        Assert.Equal("v2.2.18", Picked(list, rc: false));
    }

    [Fact]
    public void Stable_ignores_an_rc_tag_even_when_the_host_did_not_mark_it_as_a_prerelease() =>
        Assert.Equal("v2.2.17", Picked(Releases(("v2.2.18-rc.1", false, false), ("v2.2.17", false, false)), rc: false));

    [Fact]
    public void Stable_ignores_a_stable_looking_tag_the_host_marks_as_a_prerelease() =>
        Assert.Null(Picked(Releases(("v2.2.18", true, false)), rc: false));

    [Fact]
    public void Release_candidate_takes_the_highest_version_not_the_first_listed()
    {
        // GitHub lists by creation date: an rc.10 made before a fix to rc.2's notes, a re-made old release, and so on.
        var list = Releases(("v2.2.18-rc.2", true, false), ("v2.2.17", false, false), ("v2.2.18-rc.10", true, false), ("v2.2.18-rc.1", true, false));
        Assert.Equal("v2.2.18-rc.10", Picked(list, rc: true));
    }

    [Fact]
    public void Release_candidate_takes_a_newer_stable_release_over_its_candidates() =>
        Assert.Equal("v2.2.18", Picked(Releases(("v2.2.18-rc.2", true, false), ("v2.2.18", false, false), ("v2.2.18-rc.1", true, false)), rc: true));

    [Fact]
    public void Release_candidate_skips_drafts_and_other_prerelease_kinds()
    {
        var list = Releases(("v2.2.19-rc.1", true, true), ("v2.2.19-beta.1", true, false), ("v2.2.19", true, false),
            ("v2.2.18-rc.1", true, false), ("v2.2.17", false, false));
        Assert.Equal("v2.2.18-rc.1", Picked(list, rc: true));
    }

    [Fact]
    public void A_single_latest_release_answer_is_checked_the_same_way()
    {
        var one = JsonSerializer.SerializeToElement(new { tag_name = "v2.2.18-rc.1", prerelease = true, draft = false });
        Assert.Null(Picked(one, rc: false));
        Assert.Equal("v2.2.18-rc.1", Picked(one, rc: true));
    }

    [Fact]
    public void An_empty_list_offers_nothing()
    {
        Assert.Null(Picked(Releases(), rc: true));
        Assert.Null(Picked(Releases(), rc: false));
    }

    // ---- Settings > Launcher version: the list to install from ------------------------------------------------------

    private static string[] Installable(JsonElement releases) =>
        LauncherUpdateService.InstallableReleases(releases).Select(r => r.GetProperty("tag_name").GetString()!).ToArray();

    [Fact]
    public void The_version_list_is_newest_first_with_candidates_and_without_drafts_or_other_prereleases()
    {
        var list = Releases(("v2.2.16", false, false), ("v2.2.18-rc.1", true, false), ("v2.2.19", false, true),
            ("v2.2.18-beta.1", true, false), ("v2.2.18-rc.10", true, false), ("v2.2.17", false, false), ("v2.2.18-rc.2", true, false),
            ("v2.2.20", true, false), ("nightly", false, false));
        Assert.Equal(["v2.2.18-rc.10", "v2.2.18-rc.2", "v2.2.18-rc.1", "v2.2.17", "v2.2.16"], Installable(list));
    }

    [Fact]
    public void The_version_list_shows_a_version_once() =>
        Assert.Equal(["v2.2.17"], Installable(Releases(("v2.2.17", false, false), ("2.2.17", false, false))));

    [Fact]
    public void An_empty_repository_lists_no_versions() => Assert.Empty(Installable(Releases()));

    // ---- No automatic downgrade -------------------------------------------------------------------------------------

    [Fact]
    public void Back_on_stable_a_newer_release_candidate_stays_and_waits()
    {
        Assert.False(LauncherUpdateService.IsNewer("v2.2.17", "2.2.18-rc.2"));
        Assert.Contains("release candidate", LauncherUpdateService.Describe("v2.2.17", "2.2.18-rc.2"));
        Assert.True(LauncherUpdateService.IsNewer("v2.2.18", "2.2.18-rc.2"));   // its final release is offered
        Assert.StartsWith("Update available", LauncherUpdateService.Describe("v2.2.18", "2.2.18-rc.2"));
        Assert.StartsWith("You are up to date", LauncherUpdateService.Describe("v2.2.18", "2.2.18"));
    }

    // ---- Signatures -------------------------------------------------------------------------------------------------

    [Theory]
    [InlineData("v2.2.18-rc.1")]
    [InlineData("v2.2.17-rc.1")]   // every release candidate, even one numbered below the first signed release
    [InlineData("v2.2.18")]
    [InlineData("v2.2.19-rc.3")]
    [InlineData("v3.0.0")]
    [InlineData("v2.2.18-beta.1")] // not a plain version: signed
    [InlineData("")]
    public void Release_candidates_and_new_releases_require_a_signature(string tag) =>
        Assert.True(LauncherReleaseSignature.RequiresSignature(tag));

    [Theory]
    [InlineData("v2.2.17")]
    [InlineData("v2.1.5")]
    public void Only_stable_releases_before_signing_began_may_be_unsigned(string tag) =>
        Assert.False(LauncherReleaseSignature.RequiresSignature(tag));

    private static (byte[] Key, byte[] Manifest, byte[] Signature) SignedFor(string version, string name)
    {
        var generator = new Ed25519KeyPairGenerator();
        generator.Init(new Ed25519KeyGenerationParameters(new SecureRandom()));
        var pair = generator.GenerateKeyPair();
        var manifest = Encoding.UTF8.GetBytes(
            $$"""{"format":"americas-launcher-release-v1","version":"{{version}}","assets":[{"platform":"linux-x64","name":"{{name}}","sha256":"{{new string('a', 64)}}"}]}""");
        var signer = new Ed25519Signer();
        signer.Init(true, pair.Private);
        signer.BlockUpdate(manifest, 0, manifest.Length);
        return (((Ed25519PublicKeyParameters)pair.Public).GetEncoded(), manifest, signer.GenerateSignature());
    }

    [Fact]
    public void A_signed_release_candidate_verifies_with_its_exact_tag()
    {
        const string tag = "v2.2.18-rc.1";
        var name = LauncherUpdateService.AssetName(tag, windows: false, appImage: false);
        var (key, manifest, signature) = SignedFor(tag, name);
        Assert.Equal(new string('a', 64), LauncherReleaseSignature.Verify(manifest, signature, tag, "linux-x64", name, key));
    }

    [Fact]
    public void A_signed_release_candidate_cannot_stand_in_for_another_version()
    {
        var name = LauncherUpdateService.AssetName("v2.2.18-rc.1", windows: false, appImage: false);
        var (key, manifest, signature) = SignedFor("v2.2.18-rc.1", name);
        // Offered as rc.2 or as the final release, the rc.1 manifest is refused.
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, signature, "v2.2.18-rc.2", "linux-x64", name, key));
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, signature, "v2.2.18", "linux-x64", name, key));
    }

    [Fact]
    public void A_release_candidate_without_its_signature_is_refused()
    {
        var name = LauncherUpdateService.AssetName("v2.2.18-rc.1", windows: false, appImage: false);
        var (key, manifest, _) = SignedFor("v2.2.18-rc.1", name);
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, null, "v2.2.18-rc.1", "linux-x64", name, key));
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, new byte[64], "v2.2.18-rc.1", "linux-x64", name, key));
    }

    // ---- Settings ---------------------------------------------------------------------------------------------------

    [Fact]
    public void Existing_settings_without_a_channel_stay_on_stable()
    {
        var config = JsonSerializer.Deserialize<AppConfig>("""{"AutoUpdate":true}""")!;
        Assert.Equal(LauncherUpdateChannel.Stable, config.LauncherUpdateChannel);
        Assert.False(LauncherUpdateChannel.WantsReleaseCandidates(config.LauncherUpdateChannel));
        Assert.False(LauncherUpdateChannel.WantsReleaseCandidates(new AppConfig().LauncherUpdateChannel));
    }

    [Theory]
    [InlineData("beta", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("stable", false)]
    [InlineData("rc", true)]
    [InlineData(" RC ", true)]
    public void Only_rc_opts_in_and_unknown_values_load_as_stable(string? saved, bool rc)
    {
        var config = JsonSerializer.Deserialize<AppConfig>(JsonSerializer.Serialize(new { LauncherUpdateChannel = saved }))!;
        Assert.Equal(rc, LauncherUpdateChannel.WantsReleaseCandidates(config.LauncherUpdateChannel));
    }

    [Fact]
    public void The_release_candidate_choice_survives_saving_and_loading()
    {
        var saved = JsonSerializer.Serialize(new AppConfig { LauncherUpdateChannel = LauncherUpdateChannel.ReleaseCandidate });
        Assert.True(LauncherUpdateChannel.WantsReleaseCandidates(JsonSerializer.Deserialize<AppConfig>(saved)!.LauncherUpdateChannel));
    }
}
