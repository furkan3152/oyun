A=/tmp/ow-work/apk; G=$A/game/Library/Bee/Android; R=$A/game/Library/Bee/artifacts
while [ $(df -m / | awk 'END{print $4}') -lt 1700 ]; do sleep 5; done
mkdir -p $G $A/out; mount -t tmpfs -o size=6200m apkprj $G && mount -t tmpfs -o size=1000m apkout $A/out || exit 1
( while [ -d $G ] && ! grep -q "^exit" $A/android.out; do sleep 2; a=$(ls -d $R/objcopy_*/libil2cpp.dbg.so 2>/dev/null | head -1); [ -n "$a" ] && for b in $R/Android/il2cppOutput/build/arm64-v8a/libil2cpp.dbg.so $R/Android/d8kzr/libil2cpp.so; do [ -f $b ] && [ ! $a -ef $b ] && cmp -s $a $b && ln -f $a $b; done; done ) &
NEED=9500 FLOOR=800 $A/bin/unity.sh $A/android.log -nographics -job-worker-count 3 -buildTarget Android -executeMethod OneWatching.EditorTools.PlayerBuild.AndroidTest -lastchapter 1 -smallcode -out $A/out -quit
grep -E "BUILD (OK|FAILED)|error CS|Phone content" $A/android.log | cut -c1-300
df -m $G $A/out | tail -2; du -sm $R $A/game/Library/PlayerDataCache; ls -la $A/out/AndroidTest
grep -q "BUILD OK" $A/android.log && mkdir -p $A/done && cp $A/out/AndroidTest/* $A/done/
pkill -f "AssetImportWorkerHW0 -projectPath $A/game"; sleep 2
umount $G; umount $A/out; echo finished
