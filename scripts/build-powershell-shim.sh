#!/usr/bin/env bash
# SPDX-License-Identifier: GPL-2.0-only
# Rebuilds the powershell.exe the launcher puts into the Wine prefix (src/AmericasLauncher.Core/Data/WinePowerShell),
# from powershell-shim.c beside it. Needs MinGW-w64 (Fedora: mingw64-gcc; Debian/Ubuntu: gcc-mingw-w64-x86-64).
# The built file is kept in the repository, so a launcher build does not need MinGW.
set -euo pipefail
dir="$(cd "$(dirname "$0")/../src/AmericasLauncher.Core/Data/WinePowerShell" && pwd)"
x86_64-w64-mingw32-gcc -O2 -s -municode -Wall -o "$dir/powershell.exe" "$dir/powershell-shim.c"
sha256sum "$dir/powershell.exe"
