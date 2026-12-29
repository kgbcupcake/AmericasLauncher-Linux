// SPDX-License-Identifier: GPL-2.0-only
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Services;
using Xunit;

namespace AmericasLauncher.Core.Tests;

/// <summary>
/// FasterMP on the Mods page: its GitHub repository is blocked, so its client (sixm-mod-pN.zip: sixm.dll and
/// sixm_host.dll) comes from fastermp.app, checked against the SHA256SUMS.txt there, and goes into the runner's mods folder.
/// </summary>
public sealed class FasterMpSourceTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("al-fastermp-").FullName;
    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static readonly PortwatchMod Mod = new("fastermp", "FasterMP", "traidy2222/FasterMP", "github.com", "multiplayer",
        [], "", "", "", "", 0, 0, DateTimeOffset.Now, []);

    private const string Sums = """
        8141961b110b5e1c7ba1207d3ef5abdbf5450d43bc24840e5897ee2a98081b57  SixM-Windows-Launcher.zip
        19d5a60d0a9e429ffdfd07fe85c3b164a494a75477b99c1bd8edd14c48db0b9d  sixm-mod-p11.zip
        c10d36f76b7bd0e8ff12d1824d28e95e455a114b80836b188f3ba3ffaba64061  sixm.dll
        aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa  sixm-mod-p9.zip
        83a821911ecc7642355dafce7c3f85be7a4586fb39306ef490c738085e292b75  FasterMP.exe
        """;

    /// <summary>The smallest x64 DLL the package check accepts: DOS and PE headers, one section.</summary>
    private static byte[] Dll()
    {
        var b = new byte[0x400];
        b[0] = (byte)'M'; b[1] = (byte)'Z';
        BitConverter.GetBytes(0x40).CopyTo(b, 0x3C);                 // e_lfanew
        "PE\0\0"u8.ToArray().CopyTo(b, 0x40);
        BitConverter.GetBytes((ushort)0x8664).CopyTo(b, 0x44);       // AMD64
        BitConverter.GetBytes((ushort)1).CopyTo(b, 0x46);            // one section
        BitConverter.GetBytes((ushort)0xF0).CopyTo(b, 0x54);         // optional header size
        BitConverter.GetBytes((ushort)0x2022).CopyTo(b, 0x56);       // DLL, executable, large address aware
        BitConverter.GetBytes((ushort)0x20B).CopyTo(b, 0x58);        // PE32+
        BitConverter.GetBytes(0x200).CopyTo(b, 0x58 + 32);           // section alignment
        BitConverter.GetBytes(0x200).CopyTo(b, 0x58 + 36);           // file alignment
        BitConverter.GetBytes(16).CopyTo(b, 0x58 + 108);             // data directories
        var section = 0x58 + 0xF0;
        ".text"u8.ToArray().CopyTo(b, section);
        BitConverter.GetBytes(0x200).CopyTo(b, section + 16);        // raw size
        BitConverter.GetBytes(0x200).CopyTo(b, section + 20);        // raw pointer
        return b;
    }

    private byte[] ClientZip()
    {
        using var zip = new MemoryStream();
        using (var archive = new ZipArchive(zip, ZipArchiveMode.Create, leaveOpen: true))
            foreach (var (name, content) in new[] { ("sixm.dll", Dll()), ("sixm_host.dll", Dll()), ("LICENSE.txt", "GPL"u8.ToArray()),
                         ("README.txt", "x"u8.ToArray()), ("RNNOISE-LICENSE.txt", "x"u8.ToArray()), ("host-source.json", "{}"u8.ToArray()) })
                using (var s = archive.CreateEntry(name).Open()) s.Write(content);
        return zip.ToArray();
    }

    /// <summary>fastermp.app as the launcher sees it: SHA256SUMS.txt, and the client zip (HEAD for its size, GET for it).</summary>
    private sealed class Site(string sums, byte[] zip) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var url = request.RequestUri!.ToString();
            if (url == "https://fastermp.app/downloads/SHA256SUMS.txt")
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(sums) });
            if (url.StartsWith("https://fastermp.app/downloads/sixm-mod-p", StringComparison.Ordinal))
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                    { Content = new ByteArrayContent(request.Method == HttpMethod.Head ? [] : zip) { Headers = { ContentLength = zip.Length } } });
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    [Fact]
    public void The_newest_client_zip_is_read_from_the_sums_file()
    {
        var client = FasterMpSource.ClientIn(Sums);
        Assert.Equal(("sixm-mod-p11.zip", "19d5a60d0a9e429ffdfd07fe85c3b164a494a75477b99c1bd8edd14c48db0b9d", 11), client);
        Assert.Null(FasterMpSource.ClientIn("83a821911ecc7642355dafce7c3f85be7a4586fb39306ef490c738085e292b75  FasterMP.exe"));
    }

    [Fact]
    public void A_rebuilt_zip_of_the_same_name_is_a_new_version() =>
        Assert.NotEqual(FasterMpSource.Version(11, new string('a', 64)), FasterMpSource.Version(11, new string('b', 64)));

    [Theory]
    [InlineData("sixm-mod-p11.zip", "https://fastermp.app/downloads/sixm-mod-p11.zip")]
    [InlineData("FasterMP.exe", null)]   // its Windows launcher is never what the Mods page downloads
    [InlineData("../sixm-mod-p11.zip", null)]
    public void Only_the_client_zip_is_downloaded_from_the_site(string name, string? url) =>
        Assert.Equal(url, FasterMpSource.DownloadUrl(name)?.ToString());

    [Theory]
    [InlineData("fastermp", "x/y", true)]
    [InlineData("other", "traidy2222/FasterMP", true)]
    [InlineData("vi-mp", "VI-MP/VI-MP", false)]
    public void Portwatchs_fastermp_entry_is_recognised(string id, string repo, bool expected) =>
        Assert.Equal(expected, FasterMpSource.IsFasterMp(id, repo));

    [Fact]
    public async Task Its_client_installs_into_the_runners_mods_folder()
    {
        var zip = ClientZip();
        var sums = $"{Convert.ToHexString(SHA256.HashData(zip)).ToLowerInvariant()}  sixm-mod-p12.zip\n";
        var client = new PortwatchClient(new HttpClient(new Site(sums, zip)));
        var asset = Assert.Single(await client.ReleasesAsync(Mod, default));
        Assert.Equal("sixm-mod-p12.zip", asset.Name);
        Assert.StartsWith("p12-", asset.Tag);

        File.WriteAllText(Path.Combine(_root, "runner.exe"), "x");
        Directory.CreateDirectory(Path.Combine(_root, "mods"));
        var runner = new PortwatchRunner("any", "Any runner", Path.Combine(_root, "runner.exe"), Path.Combine(_root, "mods"));
        using var file = await client.DownloadAsync(asset, null, default);
        using var package = PortwatchPackage.Prepare(file, asset.Name, runner, default);
        Assert.Equal(new[] { "mods/sixm.dll", "mods/sixm_host.dll" },
            package.Paths.Select(p => Path.GetRelativePath(_root, p).Replace('\\', '/')).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task A_zip_that_does_not_match_the_sums_file_is_refused()
    {
        var zip = ClientZip();
        var client = new PortwatchClient(new HttpClient(new Site($"{new string('0', 64)}  sixm-mod-p12.zip\n", zip)));
        var asset = Assert.Single(await client.ReleasesAsync(Mod, default));
        var e = await Assert.ThrowsAsync<InvalidDataException>(() => client.DownloadAsync(asset, null, default));
        Assert.Contains("fastermp.app", e.Message);
    }
}
