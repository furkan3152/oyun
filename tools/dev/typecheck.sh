#!/usr/bin/env bash
# Type-checks the runtime assemblies with the Editor's own Roslyn, without a licence or an open Editor.
# usage: tools/dev/typecheck.sh [Assembly ...]   (Core is always compiled first)
set -u
ED="${UNITY_DATA:-/root/Unity/Hub/Editor/6000.7.1f1/Editor/Data}"
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"; SRC="$ROOT/game/Assets/OneWatching"
OUT="${TYPECHECK_OUT:-/tmp/ow-typecheck}"; mkdir -p "$OUT/njson"
NJ="$(find "$OUT/njson" -name Newtonsoft.Json.dll | grep -v AOT | head -1)"
if [ -z "$NJ" ]; then tar -xzf "$ED"/Resources/PackageManager/Editor/com.unity.nuget.newtonsoft-json-*.tgz -C "$OUT/njson"; NJ="$(find "$OUT/njson" -name Newtonsoft.Json.dll | grep -v AOT | head -1)"; fi
CSC="$(find "$ED/DotNetSdk/sdk" -path '*bincore/csc.dll' | head -1)"
REFS=(); for d in "$ED"/NetStandard/ref/2.1.0/*.dll "$ED"/Managed/UnityEngine/UnityEngine*.dll "$ED"/Managed/UnityEngine/Unity.Scripting.dll "$OUT"/packages/dll/*.dll "$NJ" ${EXTRA_REFS:-}; do [ -f "$d" ] && REFS+=("-r:$d"); done
rc=0
for A in Core $(printf '%s\n' "$@" | grep -v '^Core$'); do
  CORE=(); [ "$A" != Core ] && CORE=("-r:$OUT/OneWatching.Core.dll")
  mapfile -t F < <(find "$SRC/$A" -name '*.cs' -not -path '*/Editor/*')
  [ ${#F[@]} -eq 0 ] && { echo "$A: no sources"; continue; }
  if "$ED/DotNetSdk/dotnet" "$CSC" -nologo -noconfig -nostdlib -target:library -langversion:9.0 -define:UNITY_STANDALONE,UNITY_6000_0_OR_NEWER -nowarn:0649,0169,0414,1701,1702 -out:"$OUT/OneWatching.$A.dll" "${REFS[@]}" "${CORE[@]}" "${F[@]}"; then echo "$A: ok (${#F[@]} files)"; else echo "$A: FAILED"; rc=1; fi
done
exit $rc
