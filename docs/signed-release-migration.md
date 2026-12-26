# Signed launcher updates

Starting with `v2.2.18`, the release pipeline publishes `release-manifest.json` and a raw 64-byte Ed25519 signature in `release-manifest.sig`. The manifest binds the release tag, platform, asset filename, and SHA-256 hash. The launcher pins the public key in its Core assembly and verifies the signature and selected package before replacing any installed file. The Linux `install-linux.sh --release` path performs the same checks.

## Migration

1. Publish the first signed release as `v2.2.18` or newer. The release workflow must complete its build, tests, package checks, signing, and signature verification before GitHub or GTAHub publication. Both hosts receive the same manifest, signature, packages, and `SHA256SUMS`.
2. Existing installations can discover the new release. Versions built before signature verification cannot enforce the new trust policy; their automatic updater checks GitHub's asset digest when provided. For a verified transition on Linux, use the updated `scripts/install-linux.sh --release` from a trusted source. It checks the signature and hash before replacing the installation. A Windows migration requires a signed Windows package and an installer or updater that verifies it; the current release workflow publishes Linux packages only.
3. New launchers may install unsigned releases older than `v2.2.18` for compatibility. They reject a missing or invalid signature for `v2.2.18` and later, even if GitHub omits the signed assets from its API response. Any release with one signed metadata asset must provide both and pass verification.
4. Keep the signing key offline except for the configured `RELEASE_SIGNING_KEY` GitHub Actions secret. A future key rotation needs a launcher release that trusts the new key before releases switch to it; changing the secret alone will make the release job fail its public-key check.

The signing secret accepts PKCS#8 PEM, base64 PKCS#8 DER, or a base64 32-byte Ed25519 seed. The workflow checks that the private key derives the embedded public key, and never writes the secret to logs or release assets.
