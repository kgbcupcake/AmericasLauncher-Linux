// SPDX-License-Identifier: GPL-2.0-only
using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace AmericasLauncher.Services;

/// <summary>
/// AmericasM's detached release signatures (FILE.sig.json beside each release file): a BLAKE3 digest of the file and an
/// Ed25519 signature over AmericasM's transcript (crates/americasm-proto/src/asi_sign.rs):
/// <c>"AMERICASM-ASI-RELEASE-V1\0" || u32le(len version) || version || u32le(len filename) || filename || blake3[32]</c>.
/// A file is accepted only when its digest matches and the signature is by <see cref="OfficialPubkeyHex"/>, the key
/// AmericasM's own installer pins (apps/americasm-installer/src/locator.rs, OFFICIAL_RELEASE_PUBKEY_HEX), not merely the
/// key the sidecar names. Its releases on git.gtahub.st sign AmericasM-Setup.exe this way instead of listing it in
/// SHA256SUMS.txt.
/// </summary>
public static class AmericasMSignature
{
    /// <summary>The key behind AmericasM's releases since its 1.0.0 fresh start (2026-12-11).</summary>
    public const string OfficialPubkeyHex = "dbcc7b2b3a2d5cda645c04c7f73132f406e714e7910f0a7185c89ea4bbc7ffea";

    private static readonly byte[] Domain = Encoding.ASCII.GetBytes("AMERICASM-ASI-RELEASE-V1\0");
    private const int MaxSidecarBytes = 8 * 1024;

    /// <summary>A sidecar's fields.</summary>
    public sealed record Sidecar(string Version, string Filename, byte[] Blake3, byte[] Pubkey, byte[] Signature);

    /// <summary>The sidecar in <paramref name="json"/>, or null when it is malformed.</summary>
    public static Sidecar? Parse(string json)
    {
        if (json.Length > MaxSidecarBytes) return null;
        try
        {
            using var doc = JsonDocument.Parse(json);
            var e = doc.RootElement;
            string? S(string key) => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
            byte[]? Hex(string key, int length) =>
                S(key) is { } h && h.Length == length * 2 && h.All(Uri.IsHexDigit) ? Convert.FromHexString(h) : null;
            var version = S("version");
            var filename = S("filename");
            if (string.IsNullOrEmpty(version) || version.Length > 64 || string.IsNullOrEmpty(filename) || filename.Length > 128) return null;
            if (Hex("blake3_hex", 32) is not { } digest || Hex("signer_pubkey_hex", 32) is not { } pubkey || Hex("signature_hex", 64) is not { } signature) return null;
            return new Sidecar(version, filename, digest, pubkey, signature);
        }
        catch (JsonException) { return null; }
    }

    /// <summary>The BLAKE3 digest of a file.</summary>
    public static byte[] Blake3Of(Stream stream)
    {
        var digest = new Blake3Digest(256);
        var buffer = new byte[1 << 16];
        int read;
        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0) digest.BlockUpdate(buffer, 0, read);
        var hash = new byte[32];
        digest.DoFinal(hash, 0);
        return hash;
    }

    /// <summary>AmericasM's signing transcript for a file.</summary>
    public static byte[] Transcript(string version, string filename, byte[] blake3)
    {
        var v = Encoding.UTF8.GetBytes(version);
        var f = Encoding.UTF8.GetBytes(filename);
        var out_ = new byte[Domain.Length + 4 + v.Length + 4 + f.Length + 32];
        var span = out_.AsSpan();
        Domain.CopyTo(span);
        span = span[Domain.Length..];
        BinaryPrimitives.WriteUInt32LittleEndian(span, (uint)v.Length);
        v.CopyTo(span[4..]);
        span = span[(4 + v.Length)..];
        BinaryPrimitives.WriteUInt32LittleEndian(span, (uint)f.Length);
        f.CopyTo(span[4..]);
        blake3.CopyTo(span[(4 + f.Length)..]);
        return out_;
    }

    /// <summary>
    /// Why the file is refused, or null when it is genuine: its name is <paramref name="filename"/>, its digest is
    /// <paramref name="blake3"/>, and the sidecar is signed by <paramref name="pubkeyHex"/> (the official key by default).
    /// </summary>
    public static string? Check(Sidecar sidecar, string filename, byte[] blake3, string pubkeyHex = OfficialPubkeyHex)
    {
        if (!string.Equals(sidecar.Filename, filename, StringComparison.Ordinal))
            return $"its signature is for {sidecar.Filename}, not {filename}";
        var pinned = Convert.FromHexString(pubkeyHex);
        if (!sidecar.Pubkey.AsSpan().SequenceEqual(pinned))
            return "it is signed by an unknown key, not AmericasM's release key";
        if (!sidecar.Blake3.AsSpan().SequenceEqual(blake3))
            return "its BLAKE3 digest does not match its signature (the file is changed or damaged)";
        var verifier = new Ed25519Signer();
        verifier.Init(false, new Ed25519PublicKeyParameters(pinned));
        var transcript = Transcript(sidecar.Version, sidecar.Filename, blake3);
        verifier.BlockUpdate(transcript, 0, transcript.Length);
        return verifier.VerifySignature(sidecar.Signature) ? null : "its Ed25519 signature is not valid";
    }
}
