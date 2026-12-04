#!/usr/bin/env bash
# Starts XCL the way the launcher does, with GPU timing on, and prints the frame rates and the
# heaviest shader programs when the game closes.
#
#   scripts/xcl-measure.sh [seconds]
#
# seconds: how long after the first picture the 16 timed frames begin (default 300).
# Be at the spot you want measured before that time is up, and stay there for a minute.
set -euo pipefail

AFTER="${1:-300}"
ROOT="$HOME/.local/share/AmericasLauncher"
EXE="$ROOT/sources/xcl/target/x86_64-pc-windows-msvc/release/xcl.exe"
GAME='X:\Games\Grand Theft Auto VI\game'
XCL_LOG="$ROOT/prefix/drive_c/users/steamuser/AppData/Local/XCL/RockstarGamesInc.28872443D20A7/logs/xcl.log"
OUT="$ROOT/logs/xcl-measure-$(date +%Y%m%d-%H%M%S)"

[ -f "$EXE" ] || { echo "xcl.exe is not built: $EXE"; exit 1; }
if pgrep -f 'darner\.exe|xcl\.exe|victory\.exe' >/dev/null; then
    echo "A runner is still open. Close it first: the card has no memory for two."
    exit 1
fi

mkdir -p "$ROOT/logs"
cp -f "$ROOT/dxc/bin/x64/dxcompiler.dll" "$ROOT/dxc/bin/x64/dxil.dll" "$ROOT/prefix/drive_c/windows/system32/"

echo "Timing 16 frames starting $AFTER s after the first picture. Close the game when you are done."
( while sleep 2; do nvidia-smi --query-gpu=utilization.gpu,memory.used --format=csv,noheader,nounits; done ) > "$OUT.gpu.csv" &
SMI=$!
trap 'kill $SMI 2>/dev/null || true' EXIT

env WINEPREFIX="$ROOT/prefix" GAMEID=umu-0 PROTONPATH=GE-Proton PROTON_VERB=runinprefix \
    WINEDLLOVERRIDES='d3d8,d3d9,d3d10core,d3d11,dxgi,d3d12,d3d12core=n;nvapi64,nvapi,nvofapi64=n,b;nvcuda=b' \
    XCL_DXC_DIR='X:\.local\share\AmericasLauncher\dxc\bin\x64' \
    XCL_GPU_TIMES="16,$AFTER" \
    umu-run "$EXE" run "$GAME" > "$OUT.console.log" 2>&1 || echo "XCL ended with code $?"

kill $SMI 2>/dev/null || true
cp -f "$XCL_LOG" "$OUT.xcl.log" 2>/dev/null || true

echo
echo "== Frame rates (every 300 frames) =="
grep -a 'fps over the last 300' "$OUT.xcl.log" | tail -n 20 || echo "none: no picture was reached"
echo
echo "== GPU times =="
grep -a -c 'GPU times:' "$OUT.xcl.log" || true
echo
echo "== Card: load % and memory MB, highest =="
sort -t, -k2 -n "$OUT.gpu.csv" | tail -n 1
echo
echo "Files: $OUT.xcl.log  $OUT.console.log  $OUT.gpu.csv"
