#!/usr/bin/env python3
"""Sign release-manifest.json with the CI-only RELEASE_SIGNING_KEY secret."""

import base64
import argparse
import os
import subprocess
import sys
import tempfile
from pathlib import Path


PUBLIC_KEY_SPKI = "MCowBQYDK2VwAyEAU95JrEvUHLK4CX2t0DS9oKfgw77axgQqVMaGaGZxyzE="


def fail(message):
    sys.exit(message)


def private_key_bytes(secret):
    value = secret.strip()
    if value.startswith("-----BEGIN PRIVATE KEY-----"):
        return value.encode("ascii"), "PEM"
    try:
        data = base64.b64decode(value, validate=True)
    except ValueError:
        fail("RELEASE_SIGNING_KEY must be PKCS#8 PEM or base64 PKCS#8 DER/32-byte seed")
    if data.startswith(b"-----BEGIN PRIVATE KEY-----"):
        return data, "PEM"
    if len(data) == 32:
        # PKCS#8 PrivateKeyInfo for an Ed25519 seed (RFC 8410).
        data = bytes.fromhex("302e020100300506032b657004220420") + data
    return data, "DER"


parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("directory", type=Path)
parser.add_argument("--test-public-key-spki", help="Use only with temporary local test keys")
args = parser.parse_args()
if args.test_public_key_spki and os.environ.get("GITHUB_ACTIONS") == "true":
    fail("A test public key cannot be used in GitHub Actions")
directory = args.directory
manifest = directory / "release-manifest.json"
if not manifest.is_file():
    fail(f"Missing {manifest}")
secret = os.environ.get("RELEASE_SIGNING_KEY")
if not secret:
    fail("RELEASE_SIGNING_KEY is not configured")
key_bytes, key_format = private_key_bytes(secret)

with tempfile.TemporaryDirectory() as temp:
    private = Path(temp) / "release-private.key"
    private.write_bytes(key_bytes)
    private.chmod(0o600)
    derived = subprocess.run(
        ["openssl", "pkey", "-in", str(private), "-inform", key_format, "-pubout", "-outform", "DER"],
        capture_output=True,
    )
    if derived.returncode != 0:
        fail("RELEASE_SIGNING_KEY is not a valid Ed25519 private key")
    expected = args.test_public_key_spki or PUBLIC_KEY_SPKI
    if derived.stdout != base64.b64decode(expected):
        fail("RELEASE_SIGNING_KEY does not match the embedded release public key")
    signed = subprocess.run(
        ["openssl", "pkeyutl", "-sign", "-inkey", str(private), "-keyform", key_format,
         "-rawin", "-in", str(manifest), "-out", str(directory / "release-manifest.sig")],
        capture_output=True,
    )
    if signed.returncode != 0:
        fail("Could not sign release manifest")
if (directory / "release-manifest.sig").stat().st_size != 64:
    fail("Signing produced an invalid Ed25519 signature")
print("Signed release manifest with the configured Ed25519 key")
