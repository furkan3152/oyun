#!/usr/bin/env bash
# Type-checks the runtime assemblies with the Editor's own Roslyn, without a licence or an open Editor.
# usage: tools/dev/typecheck.sh [Assembly ...]   (Core is always compiled first)
# "Editor" is compiled with UNITY_EDITOR against the UnityEditor modules, "Tests" (EditMode + PlayMode) also against NUnit. Both get their own Core and package
# DLLs in $OUT/editor, because Unity's packages have extra members under UNITY_EDITOR.
set -u
ED="${UNITY_DATA:-/root/Unity/Hub/Editor/6000.7.1f1/Editor/Data}"
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"; SRC="$ROOT/game/Assets/OneWatching"
OUT="${TYPECHECK_OUT:-/tmp/ow-typecheck}"; mkdir -p "$OUT/njson"
NJ="$(find "$OUT/njson" -name Newtonsoft.Json.dll | grep -v AOT | head -1)"
# package DLLs: a new $OUT borrows the finished ones of the default folder, or builds them once (a few minutes)
SH="${TYPECHECK_SHARED:-/tmp/ow-typecheck}"
if [ "$OUT" != "$SH" ]; then
  [ -e "$OUT/packages" ] || { [ -f "$SH/packages/dll/Unity.RenderPipelines.Universal.Runtime.dll" ] && ln -s "$SH/packages" "$OUT/packages"; }
  [ -e "$OUT/editor" ] || { [ -f "$SH/editor/dll/Unity.AI.Navigation.dll" ] && mkdir -p "$OUT/editor/tests" && ln -s "$SH/editor/dll" "$OUT/editor/dll" && ln -s "$SH/packages/pkgs" "$OUT/editor/pkgs" && { [ -d "$SH/editor/tests/dll" ] && ln -s "$SH/editor/tests/dll" "$OUT/editor/tests/dll"; true; }; }
fi
[ -f "$OUT/packages/dll/Unity.RenderPipelines.Universal.Runtime.dll" ] || python3 "$ROOT/tools/dev/packrefs.py" "$OUT/packages" UnityEngine.UI Unity.InputSystem Unity.RenderPipelines.Core.Runtime Unity.RenderPipelines.Universal.Runtime Unity.AI.Navigation Unity.Netcode.Runtime Unity.Networking.Transport | grep FAIL
if [ -z "$NJ" ]; then tar -xzf "$ED"/Resources/PackageManager/Editor/com.unity.nuget.newtonsoft-json-*.tgz -C "$OUT/njson"; NJ="$(find "$OUT/njson" -name Newtonsoft.Json.dll | grep -v AOT | head -1)"; fi
CSC="$(find "$ED/DotNetSdk/sdk" -path '*bincore/csc.dll' | head -1)"
REFS=(); for d in "$ED"/NetStandard/ref/2.1.0/*.dll "$ED"/Managed/UnityEngine/UnityEngine*.dll "$ED"/Managed/UnityEngine/Unity.Scripting.dll "$OUT"/packages/dll/*.dll "$NJ" ${EXTRA_REFS:-}; do [ -f "$d" ] && REFS+=("-r:$d"); done
rc=0
for A in Core $(printf '%s\n' "$@" | grep -vE '^(Core|Editor|Tests)$'); do
  CORE=(); [ "$A" != Core ] && CORE=("-r:$OUT/OneWatching.Core.dll")
  mapfile -t F < <(find "$SRC/$A" -name '*.cs' -not -path '*/Editor/*')
  [ ${#F[@]} -eq 0 ] && { echo "$A: no sources"; continue; }
  if "$ED/DotNetSdk/dotnet" "$CSC" -nologo -noconfig -nostdlib -target:library -langversion:9.0 -define:UNITY_STANDALONE,UNITY_6000_0_OR_NEWER -nowarn:0649,0169,0414,1701,1702 -out:"$OUT/OneWatching.$A.dll" "${REFS[@]}" "${CORE[@]}" "${F[@]}"; then echo "$A: ok (${#F[@]} files)"; else echo "$A: FAILED"; rc=1; fi
done
case " $* " in *" Editor "*|*" Tests "*) ;; *) exit $rc;; esac

EO="$OUT/editor"; mkdir -p "$EO/dll"; [ -e "$EO/pkgs" ] || { mkdir -p "$OUT/packages/pkgs"; ln -s "$OUT/packages/pkgs" "$EO/pkgs"; }
if [ ! -f "$EO/dll/Unity.RenderPipelines.Universal.Runtime.dll" ] || [ ! -f "$EO/dll/Unity.AI.Navigation.dll" ]; then
  PACK_EDITOR=1 python3 "$ROOT/tools/dev/packrefs.py" "$EO" UnityEngine.UI UnityEditor.UI Unity.InputSystem Unity.RenderPipelines.Core.Runtime Unity.RenderPipelines.Universal.Runtime Unity.AI.Navigation | grep FAIL
fi
ER=(); for d in "$ED"/NetStandard/ref/2.1.0/*.dll "$ED"/NetStandard/Extensions/2.0.0/*.dll "$ED"/NetStandard/compat/*/shims/netfx/*.dll "$ED"/Managed/UnityEngine/Unity*.dll "$EO"/dll/*.dll "$NJ"; do [ -f "$d" ] && ER+=("-r:$d"); done
compile() { # name, extra references..., -- sources...
  local n="$1" x=(); shift; while [ "$1" != -- ]; do x+=("$1"); shift; done; shift; [ $# -eq 0 ] && { echo "$n: no sources"; return; }
  if "$ED/DotNetSdk/dotnet" "$CSC" -nologo -noconfig -nostdlib -target:library -langversion:9.0 -define:UNITY_EDITOR,UNITY_EDITOR_LINUX,UNITY_STANDALONE,UNITY_STANDALONE_LINUX,UNITY_INCLUDE_TESTS,UNITY_6000_0_OR_NEWER,UNITY_6000_7_OR_NEWER -nowarn:0649,0169,0414,1701,1702 -out:"$EO/$n.dll" "${ER[@]}" "${x[@]}" "$@"; then echo "$n: ok ($# files)"; else echo "$n: FAILED"; rc=1; fi
}
src() { [ -d "$1" ] && find "$1" -name '*.cs' "${@:2}"; }
mapfile -t F < <(src "$SRC/Core"); compile OneWatching.Core -- "${F[@]}"; C="-r:$EO/OneWatching.Core.dll"
mapfile -t F < <(src "$SRC/Editor"); compile OneWatching.Editor "$C" -- "${F[@]}"
case " $* " in *" Tests "*)
  NU="$ED/Resources/PackageManager/BuiltInPackages/com.unity.ext.nunit/net472/unity-custom/nunit.framework.dll"
  # each folder of EditMode/<Area> with the runtime assemblies that compile on their own
  FE=(); [ -f "$EO/OneWatching.Editor.dll" ] && FE+=("-r:$EO/OneWatching.Editor.dll"); for a in World Player Characters Minigames UI Audio Story Net Modes; do [ -f "$OUT/OneWatching.$a.dll" ] && FE+=("-r:$OUT/OneWatching.$a.dll"); done
  # Shared holds the helpers of several areas: in the Editor all of EditMode is one assembly, here every area gets its own copy
  for d in "$SRC"/Tests/EditMode/*/; do [ -d "$d" ] && [ "$(basename "$d")" != Shared ] || continue; mapfile -t F < <(src "$d"; src "$SRC/Tests/EditMode/Shared"); compile "Tests.$(basename "$d")" "$C" "-r:$NU" "${FE[@]}" -- "${F[@]}"; done
  [ -f "$EO/tests/dll/UnityEngine.TestRunner.dll" ] || { mkdir -p "$EO/tests"; [ -e "$EO/tests/pkgs" ] || ln -s "$OUT/packages/pkgs" "$EO/tests/pkgs"; PACK_EDITOR=1 python3 "$ROOT/tools/dev/packrefs.py" "$EO/tests" UnityEngine.TestRunner | grep -A4 FAIL; }
  mapfile -t F < <(src "$SRC/Tests/PlayMode"); compile Tests.PlayMode "$C" "-r:$NU" "-r:$EO/tests/dll/UnityEngine.TestRunner.dll" -- "${F[@]}"
  ;; esac
exit $rc
