#!/bin/bash
# android.sh: the package itself. Gradle's folder and the result lie in memory. Called by make.sh, which writes what it says to android.out.
A=/tmp/ow-work/apk; G=$A/game/Library/Bee/Android; R=$A/game/Library/Bee/artifacts; disk() { df -m / | awk 'END{print $4}'; }
end=$(( $(date +%s) + 2400 )); while [ $(disk) -lt 4400 ]; do [ $(date +%s) -ge $end ] && { echo "NOT STARTED: $(disk) MB of disk free, 4400 needed"; exit 75; }; sleep 5; done
before=$(pgrep -f GradleDaemon | tr "\n" " ")
clean() { pkill -f "AssetImportWorkerHW[0-9]* -projectPath $A/game"; for g in $(pgrep -f GradleDaemon); do case " $before " in *" $g "*) ;; *) kill $g;; esac; done; kill $links 2>/dev/null; sleep 3; for m in $G $A/out; do mountpoint -q $m && { umount $m || umount -l $m; }; done; }
mountpoint -q $G && umount $G; mountpoint -q $A/out && umount $A/out
mkdir -p $G $A/out; mount -t tmpfs -o size=6200m apkprj $G && mount -t tmpfs -o size=1000m apkout $A/out || { clean; exit 1; }
# the same library is written three times: one file is enough
( while sleep 2; do a=$(ls -d $R/objcopy_*/libil2cpp.dbg.so 2>/dev/null | head -1); [ -n "$a" ] && for b in $R/Android/il2cppOutput/build/arm64-v8a/libil2cpp.dbg.so $R/Android/*/libil2cpp.so; do [ -f $b ] && [ ! $a -ef $b ] && cmp -s $a $b && ln -f $a $b; done; done ) & links=$!
trap clean EXIT
NEED=9500 FLOOR=1800 $A/bin/unity.sh $A/android.log -nographics -job-worker-count 3 -buildTarget Android -executeMethod OneWatching.EditorTools.PlayerBuild.AndroidTest -lastchapter 1 -smallcode -lightrooms -out $A/out -quit; r=$?
grep -E "BUILD (OK|FAILED|LARGE)|error CS|Phone content|Phone pictures" $A/android.log | cut -c1-300
df -m $G $A/out | tail -2; du -sm $R $A/game/Library/PlayerDataCache 2>/dev/null; ls -la $A/out/AndroidTest
[ $r = 0 ] && grep -q "BUILD OK" $A/android.log && [ -s $A/out/AndroidTest/1watching.apk ] || { echo "no package"; exit 1; }
mkdir -p $A/done && cp $A/out/AndroidTest/1watching.apk $A/done/1watching.apk.new && mv $A/done/1watching.apk.new $A/done/1watching.apk
