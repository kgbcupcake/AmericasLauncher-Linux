// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;
using System.Text;
using AmericasLauncher.Services;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;

namespace AmericasLauncher.Core.Tests;

public sealed class LauncherReleaseSignatureTests
{
    private const string Tag = "v2.2.18";
    private const string Name = "AmericasLauncher-v2.2.18-linux-x64.tar.gz";
    private static readonly byte[] Package = Encoding.UTF8.GetBytes("temporary test package");
    private static readonly string Hash = Convert.ToHexString(SHA256.HashData(Package)).ToLowerInvariant();

    private static (byte[] Public, byte[] Manifest, byte[] Signature) Signed(string? json = null)
    {
        var generator = new Ed25519KeyPairGenerator();
        generator.Init(new Ed25519KeyGenerationParameters(new SecureRandom()));
        var pair = generator.GenerateKeyPair();
        var manifest = Encoding.UTF8.GetBytes(json ?? $$"""{"format":"americas-launcher-release-v1","version":"{{Tag}}","assets":[{"platform":"linux-x64","name":"{{Name}}","sha256":"{{Hash}}"}]}""");
        var signer = new Ed25519Signer();
        signer.Init(true, pair.Private);
        signer.BlockUpdate(manifest, 0, manifest.Length);
        return (((Ed25519PublicKeyParameters)pair.Public).GetEncoded(), manifest, signer.GenerateSignature());
    }

    [Fact]
    public async Task Valid_signature_and_package_hash_pass()
    {
        var (key, manifest, signature) = Signed();
        var hash = LauncherReleaseSignature.Verify(manifest, signature, Tag, "linux-x64", Name, key);
        Assert.Equal(Hash, hash);
        var file = Path.GetTempFileName();
        try
        {
            await File.WriteAllBytesAsync(file, Package);
            await LauncherReleaseSignature.CheckPackageHashAsync(file, hash);
        }
        finally { File.Delete(file); }
    }

    [Fact]
    public void Tampered_manifest_is_rejected()
    {
        var (key, manifest, signature) = Signed();
        manifest[^2] ^= 1;
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, signature, Tag, "linux-x64", Name, key));
    }

    [Fact]
    public void A_signature_from_a_different_key_is_rejected()
    {
        var (_, manifest, signature) = Signed();
        var (otherKey, _, _) = Signed();
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, signature, Tag, "linux-x64", Name, otherKey));
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, signature, Tag, "linux-x64", Name));
    }

    [Fact]
    public void Missing_signature_is_rejected()
    {
        var (key, manifest, _) = Signed();
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, null, Tag, "linux-x64", Name, key));
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(null, new byte[64], Tag, "linux-x64", Name, key));
    }

    [Fact]
    public async Task Tampered_package_is_rejected()
    {
        var (key, manifest, signature) = Signed();
        var hash = LauncherReleaseSignature.Verify(manifest, signature, Tag, "linux-x64", Name, key);
        var file = Path.GetTempFileName();
        try
        {
            await File.WriteAllBytesAsync(file, Encoding.UTF8.GetBytes("different package"));
            await Assert.ThrowsAsync<InvalidDataException>(() => LauncherReleaseSignature.CheckPackageHashAsync(file, hash));
        }
        finally { File.Delete(file); }
    }

    [Fact]
    public void Wrong_version_or_platform_is_rejected()
    {
        var (key, manifest, signature) = Signed();
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, signature, "v2.2.19", "linux-x64", Name, key));
        Assert.Throws<InvalidDataException>(() => LauncherReleaseSignature.Verify(manifest, signature, Tag, "linux-x64-appimage", Name, key));
    }

    [Fact]
    public void Signed_release_cutoff_prevents_stripping_the_signature()
    {
        Assert.False(LauncherReleaseSignature.RequiresSignature("v2.2.17"));
        Assert.True(LauncherReleaseSignature.RequiresSignature("v2.2.18"));
        Assert.True(LauncherReleaseSignature.RequiresSignature("v2.3.0"));
        Assert.True(LauncherReleaseSignature.RequiresSignature("invalid"));
    }
}
