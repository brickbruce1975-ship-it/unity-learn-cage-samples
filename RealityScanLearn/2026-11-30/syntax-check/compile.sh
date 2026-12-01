#!/usr/bin/env bash
# Free box syntax check. Compiles against syntax-check/UnityStubs.cs, not against Unity.
# Result is COMPILED_AGAINST_STUBS, never COMPILED_AGAINST_UNITY.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="${1:-/tmp/realityscan-syntax}"
mkdir -p "$OUT"
mcs -target:library -out:"$OUT/UnityStubs.dll" "$ROOT/syntax-check/UnityStubs.cs"
mcs -define:UNITY_EDITOR -reference:"$OUT/UnityStubs.dll" -target:library \
    -out:"$OUT/RealityScanSamples.dll" "$ROOT"/code/*.cs
echo "COMPILED_AGAINST_STUBS: $OUT/RealityScanSamples.dll"
