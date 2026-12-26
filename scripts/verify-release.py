#!/usr/bin/env python3
"""Verify release version, package contents, and release metadata."""

import argparse
import hashlib
import json
import os
import re
import subprocess
import sys
import tarfile
import tempfile
import xml.etree.ElementTree as ET
from pathlib import Path


PUBLIC_KEY_SPKI = "MCowBQYDK2VwAyEAU95JrEvUHLK4CX2t0DS9oKfgw77axgQqVMaGaGZxyzE="


def fail(message):
    sys.exit(message)


def check_deps(data, version, label):
    libraries = json.loads(data)["libraries"]
    if f"AmericasLauncher/{version}" not in libraries:
        fail(f"{label}: launcher version is not {version}")


parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("tag")
parser.add_argument("directory", nargs="?", type=Path)
parser.add_argument("--write-metadata", action="store_true")
parser.add_argument("--require-signature", action="store_true")
parser.add_argument("--test-public-key-spki", help="Use only with temporary local test keys")
args = parser.parse_args()
if args.test_public_key_spki and os.environ.get("GITHUB_ACTIONS") == "true":
    fail("A test public key cannot be used in GitHub Actions")

# A stable release (v2.2.18) or a release candidate of one (v2.2.18-rc.1). Nothing else is published.
if not re.fullmatch(r"v[0-9]+\.[0-9]+\.[0-9]+(-rc\.[0-9]+)?", args.tag):
    fail(f"Invalid release tag: {args.tag}")
version = args.tag[1:]
props = ET.parse("src/Directory.Build.props").getroot()
source_version = props.findtext("./PropertyGroup/Version")
if source_version != version:
    fail(f"Tag {args.tag} does not match src/Directory.Build.props version {source_version}")
if args.directory is None:
    print(f"Verified source version {version}")
    sys.exit(0)

directory = args.directory
names = [f"AmericasLauncher-{args.tag}-linux-x64.tar.gz", f"AmericasLauncher-{args.tag}-x86_64.AppImage"]
archive, appimage = (directory / name for name in names)
for package in (archive, appimage):
    if not package.is_file() or package.stat().st_size == 0:
        fail(f"Missing or empty release package: {package}")

with tarfile.open(archive, "r:gz") as package:
    files = {member.name.removeprefix("./"): member for member in package.getmembers()}
    for required in ("AmericasLauncher", "start.sh", "AmericasLauncher.deps.json", "Data/runners.json", "assets/logo.png"):
        if required not in files or not files[required].isfile():
            fail(f"{archive}: missing {required}")
    if files["AmericasLauncher"].mode & 0o111 == 0 or files["start.sh"].mode & 0o111 == 0:
        fail(f"{archive}: launcher or start.sh is not executable")
    check_deps(package.extractfile(files["AmericasLauncher.deps.json"]).read(), version, str(archive))

appimage.chmod(appimage.stat().st_mode | 0o111)
with tempfile.TemporaryDirectory() as temp:
    subprocess.run([str(appimage.resolve()), "--appimage-extract"], cwd=temp, check=True, stdout=subprocess.DEVNULL)
    root = Path(temp) / "squashfs-root"
    for required in ("AppRun", "americas-launcher.desktop", "americas-launcher.png", "usr/bin/AmericasLauncher", "usr/bin/start.sh", "usr/bin/AmericasLauncher.deps.json", "usr/bin/Data/runners.json", "usr/bin/assets/logo.png"):
        if not (root / required).is_file():
            fail(f"{appimage}: missing {required}")
    for required in ("AppRun", "usr/bin/AmericasLauncher", "usr/bin/start.sh"):
        if (root / required).stat().st_mode & 0o111 == 0:
            fail(f"{appimage}: {required} is not executable")
    check_deps((root / "usr/bin/AmericasLauncher.deps.json").read_bytes(), version, str(appimage))

hashes = {}
for name in names:
    digest = hashlib.sha256()
    with (directory / name).open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    hashes[name] = digest.hexdigest()

manifest = directory / "SHA256SUMS"
expected = "".join(f"{hashes[name]}  {name}\n" for name in names)
if args.write_metadata:
    manifest.write_text(expected)
if not manifest.is_file() or manifest.read_text() != expected:
    fail(f"{manifest}: SHA-256 manifest is missing or does not match release packages")

release_manifest = directory / "release-manifest.json"
payload = {
    "format": "americas-launcher-release-v1",
    "version": args.tag,
    "assets": [
        {"platform": platform, "name": name, "sha256": hashes[name]}
        for platform, name in zip(("linux-x64", "linux-x64-appimage"), names)
    ],
}
expected_json = (json.dumps(payload, separators=(",", ":"), ensure_ascii=True) + "\n").encode("utf-8")
if args.write_metadata:
    release_manifest.write_bytes(expected_json)
if not release_manifest.is_file() or release_manifest.read_bytes() != expected_json:
    fail(f"{release_manifest}: release manifest is missing or does not match release packages")

signature = directory / "release-manifest.sig"
if args.require_signature or signature.exists():
    if not signature.is_file() or signature.stat().st_size != 64:
        fail(f"{signature}: detached Ed25519 signature is missing or invalid")
    import base64

    with tempfile.TemporaryDirectory() as temp:
        key = Path(temp) / "release-public.der"
        key.write_bytes(base64.b64decode(args.test_public_key_spki or PUBLIC_KEY_SPKI))
        result = subprocess.run(
            ["openssl", "pkeyutl", "-verify", "-pubin", "-keyform", "DER", "-inkey", str(key),
             "-rawin", "-in", str(release_manifest), "-sigfile", str(signature)],
            capture_output=True,
        )
        if result.returncode != 0:
            fail(f"{signature}: Ed25519 signature verification failed")
print(f"Verified version {version}, both packages, and release metadata")
