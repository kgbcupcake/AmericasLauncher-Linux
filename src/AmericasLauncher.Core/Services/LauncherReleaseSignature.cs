// SPDX-License-Identifier: GPL-2.0-only
using System.Security.Cryptography;
using System.Text.Json;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace AmericasLauncher.Services;

/// <summary>Verifies the detached Ed25519 signature and SHA-256 hashes of launcher releases.</summary>
public static class LauncherReleaseSignature
{
    public const string PublicKeySpkiBase64 = "MCowBQYDK2VwAyEAU95JrEvUHLK4CX2t0DS9oKfgw77axgQqVMaGaGZxyzE=";
    public const string ManifestName = "release-manifest.json";
    public const string SignatureName = "release-manifest.sig";
    public const string Format = "americas-launcher-release-v1";

    // The first release that must carry the new format. Earlier unsigned releases remain installable for migration.
    private static readonly Version FirstSignedVersion = new(2, 2, 18);
    private const int MaxManifestBytes = 64 * 1024;

    /// <summary>
    /// Whether a release must carry a valid signed manifest. Kept apart from version order on purpose: 2.2.18-rc.1
    /// sorts before 2.2.18 but is still signed, as is every release candidate, and anything that is not a plain
    /// launcher version. Only stable releases older than <see cref="FirstSignedVersion"/> may be unsigned.
    /// </summary>
    internal static bool RequiresSignature(string? tag) =>
        !LauncherVersion.TryParse(tag, out var version) || version.IsReleaseCandidate || version.Number >= FirstSignedVersion;

    internal static string Platform(bool windows, bool appImage) =>
        windows ? "win-x64" : appImage ? "linux-x64-appimage" : "linux-x64";

    /// <summary>Return the signed hash for exactly this release asset, or throw before any package is installed.</summary>
    internal static string Verify(byte[]? manifest, byte[]? signature, string tag, string platform, string assetName,
        byte[]? publicKey = null)
    {
        if (manifest is not { Length: > 0 and <= MaxManifestBytes } || signature is not { Length: 64 })
            throw new InvalidDataException("The release manifest or its Ed25519 signature is missing or invalid.");

        var pinned = publicKey ?? Convert.FromBase64String(PublicKeySpkiBase64)[^32..];
        if (pinned.Length != 32) throw new ArgumentException("An Ed25519 public key must be 32 bytes.", nameof(publicKey));
        var verifier = new Ed25519Signer();
        verifier.Init(false, new Ed25519PublicKeyParameters(pinned));
        verifier.BlockUpdate(manifest, 0, manifest.Length);
        if (!verifier.VerifySignature(signature))
            throw new InvalidDataException("The release manifest has an invalid Ed25519 signature.");

        try
        {
            using var doc = JsonDocument.Parse(manifest);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                root.GetProperty("format").GetString() != Format ||
                root.GetProperty("version").GetString() != tag ||
                root.GetProperty("assets").ValueKind != JsonValueKind.Array)
                throw new InvalidDataException("The signed release manifest has the wrong format or version.");

            string? hash = null;
            foreach (var asset in root.GetProperty("assets").EnumerateArray())
            {
                var name = asset.GetProperty("name").GetString();
                var kind = asset.GetProperty("platform").GetString();
                var digest = asset.GetProperty("sha256").GetString();
                if (string.IsNullOrWhiteSpace(name) || name != Path.GetFileName(name) ||
                    string.IsNullOrWhiteSpace(kind) || digest is not { Length: 64 } || !digest.All(Uri.IsHexDigit))
                    throw new InvalidDataException("The signed release manifest contains an invalid asset.");
                if (kind == platform && name == assetName)
                {
                    if (hash != null) throw new InvalidDataException("The signed release manifest lists this asset twice.");
                    hash = digest.ToLowerInvariant();
                }
            }
            return hash ?? throw new InvalidDataException("The signed release manifest does not list this platform and asset.");
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new InvalidDataException("The signed release manifest is malformed.", ex);
        }
    }

    internal static async Task CheckPackageHashAsync(string file, string expected, CancellationToken ct = default)
    {
        await using var stream = File.OpenRead(file);
        var actual = await SHA256.HashDataAsync(stream, ct);
        if (!CryptographicOperations.FixedTimeEquals(actual, Convert.FromHexString(expected)))
            throw new InvalidDataException("The update package does not match the signed release manifest.");
    }
}
