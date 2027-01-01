#!/bin/bash
# make.sh [from] (this and the three other apk_ files lie as sync.py, android.sh, unity.sh and make.sh in apk/bin): everything from the project to the package in done/. from = sync (default), setup, pictures, android or look: goes on at that step after something has stopped it.
A=/tmp/ow-work/apk; S=${1:-sync}; T=/root/Unity/Hub/Editor/6000.7.1f1/Editor/Data/PlaybackEngines/AndroidPlayer; cd $A || exit 1; ok=; exec 9>$A/make.lock; flock -n 9 || { echo "make.sh runs already"; exit 1; }
step() { [ "$1" = "$S" ] && ok=1; [ -n "$ok" ] && echo "== $1 $(date +%T), memory $(awk '/MemAvailable/{print int($2/1024)}' /proc/meminfo) MB, disk $(df -m / | awk 'END{print $4}') MB"; }
stop() { echo "STOPPED at $1. Look into $2, then: $A/bin/make.sh $1"; exit 1; }
ed() { $A/bin/unity.sh "$@" 9>&-; }
case $S in sync|setup|pictures|android|look) ;; *) echo "unknown step $S"; exit 1;; esac
if step sync; then python3 $A/bin/sync.py || stop sync "the lines above"; fi
if step setup; then rm -f $A/setup.log; ed $A/setup.log -nographics -job-worker-count 3 -buildTarget Android -executeMethod OneWatching.EditorTools.ProjectSetup.Run -quit; r=$?; grep -E "error CS|PROJECT SETUP" $A/setup.log | sort -u | head -5 | cut -c1-300; [ $r = 0 ] && grep -q "PROJECT SETUP OK" $A/setup.log || stop setup $A/setup.log; fi
if step pictures; then rm -f $A/pictures.log; ed $A/pictures.log -nographics -job-worker-count 3 -buildTarget Android -executeMethod OneWatching.EditorTools.PhoneRules.Pictures -quit; r=$?; grep -E "Phone pictures|BuildFailedException" $A/pictures.log | head -3 | cut -c1-300; [ $r = 0 ] && grep -q "Phone pictures" $A/pictures.log || stop pictures $A/pictures.log; fi
if step android; then rm -f $A/android.log; bash $A/bin/android.sh > $A/android.out 2>&1 9>&-; r=$?; cat $A/android.out; [ $r = 0 ] || stop android "$A/android.out and $A/android.log"; fi
if step look; then
  F=$A/done/1watching.apk; [ -s $F ] || stop look "$A/done: no package there"; B=$(ls -d $T/SDK/build-tools/* | tail -1); n=$(stat -c %s $F); bad=0
  echo "size $n bytes"; [ $n -le 480000000 ] || { echo "TOO LARGE: more than 480000000 bytes"; bad=1; }
  JAVA_HOME=$T/OpenJDK $B/apksigner verify --print-certs $F 2>/dev/null | head -2; JAVA_HOME=$T/OpenJDK $B/apksigner verify $F >/dev/null 2>&1 || { echo "the signature is not valid"; bad=1; }
  $B/aapt2 dump badging $F 2>/dev/null | grep -E "^package|^sdkVersion|^minSdk|^targetSdk|application-label:|native-code|launchable" | cut -c1-200
  i=$($B/aapt2 dump badging $F 2>/dev/null | grep -oE "^application: .*icon='[^']*'" | sed "s/.*icon='//;s/'//"); echo "icon $i"; case $i in *.xml) $B/aapt2 dump xmltree --file "$i" $F | grep "E: ";; *) echo "the icon is not one in layers"; bad=1;; esac
  (cd $A/done && sha256sum 1watching.apk | tee 1watching.apk.sha256); [ $bad = 0 ] && echo "PACKAGE OK $F" || { echo "PACKAGE WITH FAULTS $F"; exit 1; }
fi
