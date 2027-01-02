#!/bin/bash
# one.sh <name> <bot arguments> : one scene or stretch in the engine, copy uc, in turns
S=/tmp/ow-work; D=$S/hands/hands-repair; U=/root/Unity/Hub/Editor/6000.7.1f1/Editor/Unity; cd $S; n=$1; L=$D/out/$n; mkdir -p $D/out
while pgrep -f "projectPath uc" >/dev/null || [ $(free -m | awk '/^Mem/{print $7}') -lt 6500 ]; do sleep 7; done
[ $(df -m --output=avail /home | tail -1) -lt 1400 ] && { echo "disk low"; exit 3; }
B=""; IFS=";" read -ra R <<< "$2"; k=0; for r in "${R[@]}"; do k=$((k+1)); B="$B${B:+;}$r -trace -profile hands_$n$k"; done
python3 night/sync.py -code > $D/out/sync.log 2>&1; rm -f $L.xml $L.log; t0=$(date +%s)
OW_REPO=/home/user/oyun OW_LAYOUT=/home/user/oyun/tools/world/layout_next.json OW_BOT="$B" nice -n 12 $U -batchmode -nographics -job-worker-count 2 -projectPath uc -runTests -testPlatform PlayMode -testFilter OneWatching.Tests.OnDemandTests.Bot -testResults $L.xml -logFile $L.log & p=$!
( while kill -0 $p 2>/dev/null; do r=$(ps -o rss= -p $p); [ "${r:-0}" -gt 7000000 ] && kill $p; sleep 5; done ) & 
wait $p; echo "$n exit $? $(( $(date +%s)-t0 )) s"; grep -hE "error CS" $L.log | sort -u | head -5
grep -ho '<test-run [^>]*' $L.xml | grep -o 'result="[^"]*" total="[0-9]*" passed="[0-9]*" failed="[0-9]*"'
