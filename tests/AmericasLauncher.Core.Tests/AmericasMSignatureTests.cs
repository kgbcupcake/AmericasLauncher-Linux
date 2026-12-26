// SPDX-License-Identifier: GPL-2.0-only
using System.Text;
using AmericasLauncher.Services;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;

namespace AmericasLauncher.Core.Tests;

/// <summary>AmericasM's signed setups (AmericasM-Setup.exe.sig.json), as its releases on git.gtahub.st publish them.</summary>
public sealed class AmericasMSignatureTests
{
    // The sidecar of git.gtahub.st/Vonsek/AmericasM v5.1.1 (AmericasM-Setup.exe, 9671168 bytes).
    private const string RealSidecar = """
        {
          "version": "5.1.1",
          "filename": "AmericasM-Setup.exe",
          "blake3_hex": "fc3fe02a2bd621f7bc5966fe7b7189151f343d4f20550f9ae6c392475b329145",
          "signer_pubkey_hex": "dbcc7b2b3a2d5cda645c04c7f73132f406e714e7910f0a7185c89ea4bbc7ffea",
          "signature_hex": "9165e8189e1e47a5e5710a98a80efc85eb1128ededc04ef2b55ac5adfc940df9e1f98b4f96703bd2f6da39fe52bc136862cd0dbb37750dc3682f11f0608a5404"
        }
        """;

    private static readonly byte[] RealDigest = Convert.FromHexString("fc3fe02a2bd621f7bc5966fe7b7189151f343d4f20550f9ae6c392475b329145");

    [Fact]
    public void The_real_v5_1_1_setup_signature_passes()
    {
        var sidecar = AmericasMSignature.Parse(RealSidecar)!;
        Assert.Null(AmericasMSignature.Check(sidecar, "AmericasM-Setup.exe", RealDigest));
    }

    [Fact]
    public void A_changed_file_is_refused()
    {
        var other = (byte[])RealDigest.Clone();
        other[0] ^= 1;
        Assert.Contains("BLAKE3", AmericasMSignature.Check(AmericasMSignature.Parse(RealSidecar)!, "AmericasM-Setup.exe", other));
    }

    [Fact]
    public void A_signature_for_another_file_is_refused() =>
        Assert.NotNull(AmericasMSignature.Check(AmericasMSignature.Parse(RealSidecar)!, "americasm.asi", RealDigest));

    [Fact]
    public void A_release_signed_with_another_key_is_refused_even_when_valid()
    {
        // Someone who can upload release files can sign with their own key; the sidecar then names that key.
        var keys = new Ed25519KeyPairGenerator();
        keys.Init(new Ed25519KeyGenerationParameters(new SecureRandom()));
        var pair = keys.GenerateKeyPair();
        var pub = ((Ed25519PublicKeyParameters)pair.Public).GetEncoded();
        var signer = new Ed25519Signer();
        signer.Init(true, pair.Private);
        var transcript = AmericasMSignature.Transcript("5.1.1", "AmericasM-Setup.exe", RealDigest);
        signer.BlockUpdate(transcript, 0, transcript.Length);
        var forged = new AmericasMSignature.Sidecar("5.1.1", "AmericasM-Setup.exe", RealDigest, pub, signer.GenerateSignature());

        Assert.Contains("unknown key", AmericasMSignature.Check(forged, "AmericasM-Setup.exe", RealDigest));
        // The same sidecar passes only for whoever pins that key.
        Assert.Null(AmericasMSignature.Check(forged, "AmericasM-Setup.exe", RealDigest, Convert.ToHexString(pub)));
    }

    [Fact]
    public void Blake3_matches_the_reference()
    {
        // BLAKE3("abc"), from the BLAKE3 reference test vectors.
        using var abc = new MemoryStream(Encoding.ASCII.GetBytes("abc"));
        Assert.Equal("6437b3ac38465133ffb63b75273a8db548c558465d79db03fd359c6cd5bd9d85",
            Convert.ToHexString(AmericasMSignature.Blake3Of(abc)).ToLowerInvariant());
    }

    [Theory]
    [InlineData("")]
    [InlineData("{}")]
    [InlineData("not json")]
    [InlineData("""{"version":"1","filename":"a","blake3_hex":"00","signer_pubkey_hex":"00","signature_hex":"00"}""")]
    public void Malformed_sidecars_are_rejected(string json) => Assert.Null(AmericasMSignature.Parse(json));
}
