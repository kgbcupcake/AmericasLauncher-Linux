`install.sh` is PengVIn's own installer, bundled so a player can install PengVIn from its Launchers card
before Radicle has synced anything.

- Source: PengVIn, `rad:z2K8fticzSEZb5PF9YDFk2GHY3V3b`, file `install.sh` at commit
  `2aba0df3a036603e61fdfbdd8408781f5c2bd4c9`.
- License: GPL-3.0, as the rest of PengVIn. It is a separate program the launcher runs with `bash`, not part
  of the launcher's own code.
- SHA-256: `c8f01fa4fc72405e6fd2b3161da3a048f7a77160a9ff798e6f73b634456ac7bf`. `PengvinService.InstallerSha256`
  holds the same value, and the launcher refuses to run a copy that does not match.

The launcher runs it as `install.sh --update --progress --installer`. It verifies the maintainer's signature on
the release it builds, and falls back to signed HTTPS downloads when the player's Radicle node has not synced.
After the first install, PengVIn updates itself from its own launcher.

To update the bundled copy, review the new `install.sh`, replace this file and update the commit above and both
SHA-256 values.
