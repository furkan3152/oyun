#!/bin/bash
# waits for uc and for memory, then project setup and a packed development player into duo/out
S=/tmp/ow-work; P=$S/duo/play; U=/root/Unity/Hub/Editor/6000.7.1f1/Editor/Unity; cd $S
free_uc(){ while ps -eo args | grep -v grep | grep -qE 'projectPath +(/tmp/ow-work/)?uc( |$)'; do sleep 2; done; }
mem(){ while [ $(free -m | awk '/^Mem/{print $7}') -lt ${MEM:-6000} ]; do sleep 2; done; }
go(){ while :; do free_uc; mem; free_uc; [ -L uc/Library/PlayerDataCache ] || { rm -rf uc/Library/PlayerDataCache/Linux642; rmdir uc/Library/PlayerDataCache; }; mkdir -p /dev/shm/duo_cache; ln -sfn /dev/shm/duo_cache uc/Library/PlayerDataCache; python3 night/sync.py; nice -n 14 $U -batchmode -nographics -job-worker-count 2 -projectPath uc "$@"; r=$?; echo "$2 exit $r $(date +%T)"; [ $r = 1 ] && grep -q "another Unity instance\|Exiting without the bug reporter" "${@: -1}" 2>/dev/null && { sleep 3; continue; }; return $r; done; }
echo "start $(date +%T)"
[ -z "$NOSETUP" ] && { go -executeMethod OneWatching.EditorTools.ProjectSetup.Run -quit -logFile $P/setup.log; grep -hE "error CS|Shader error|PROJECT SETUP|Catalog:|exists twice" $P/setup.log | sort | uniq -c | head -20 | cut -c1-250; }
go -executeMethod OneWatching.EditorTools.PlayerBuild.LinuxDev -packed -out ${OUT:-$S/duo/out} -quit -logFile $P/build.log
grep -E "BUILD (OK|FAILED)|error CS|Error building" $P/build.log | head; df -h / | tail -1; echo "end $(date +%T)"
