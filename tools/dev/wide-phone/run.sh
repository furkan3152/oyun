# run.sh bg W H ui out names...
H=/tmp/claude-0/s/282951432626/scratchpad/wide/h; D=/root/Unity/Hub/Editor/6000.7.1f1/Editor/Data/DotNetSdk/dotnet; BG=$1; W=$2; HH=$3; UI=$4; OUT=$5; shift 5; T=$H/out_$W$HH$UI; rm -rf $T; mkdir -p $T; python3 $H/css.py $T; L=$(echo "$@" | tr ' ' ',')
for i in 1 2; do nice -n 10 $D $H/bin/mock.dll $T $BG $W $HH $UI $L || exit 1; nice -n 10 node $H/shot.js $T $W $HH - measure "$@"; done
nice -n 10 $D $H/bin/mock.dll $T $BG $W $HH $UI $L; nice -n 10 node $H/shot.js $T $W $HH "$OUT" shot "$@"
