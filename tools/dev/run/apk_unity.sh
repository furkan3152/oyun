#!/bin/bash
# unity.sh <log> <args...>: waits for memory (at most WAIT minutes), starts the Editor without any secret in its environment, stops it when disk or memory gets short. Ends with the Editor's own result.
A=/tmp/ow-work/apk; U=/root/Unity/Hub/Editor/6000.7.1f1/Editor/Unity; log=$1; shift
free_mb() { awk '/MemAvailable/{print int($2/1024)}' /proc/meminfo; }; disk() { df -m / | awk 'END{print $4}'; }
end=$(( $(date +%s) + ${WAIT:-40} * 60 )); need=${NEED:-5000}
until [ $(free_mb) -ge $need ] && sleep 6 && [ $(free_mb) -ge $need ]; do [ $(date +%s) -ge $end ] && { echo "NOT STARTED: $(free_mb) MB of memory free, $need needed"; exit 75; }; sleep 5; done
echo "start $(date +%T) mem $(free_mb) disk $(disk)"; mkdir -p $A/tmp
E=(HOME=/root PATH=$PATH LANG=C.UTF-8 TMPDIR=$A/tmp)
for v in HTTPS_PROXY HTTP_PROXY https_proxy http_proxy NO_PROXY no_proxy SSL_CERT_FILE SSL_CERT_DIR JAVA_TOOL_OPTIONS _JAVA_OPTIONS CURL_CA_BUNDLE NODE_EXTRA_CA_CERTS OW_LAYOUT OW_REPO; do [ -n "${!v}" ] && E+=("$v=${!v}"); done
setsid env -i "${E[@]}" nice -n 12 $U -batchmode -projectPath $A/game "$@" -logFile $log & p=$!
trap 'kill -9 -- -$p 2>/dev/null' INT TERM
low=999999
while kill -0 $p 2>/dev/null; do f=$(disk); [ $f -lt $low ] && low=$f; [ $f -lt ${FLOOR:-1800} ] && { echo "DISK SHORT $f, stopping"; kill -9 -- -$p; }; [ $(free_mb) -lt 1000 ] && { echo "MEMORY SHORT, stopping"; kill -9 -- -$p; }; sleep .3; done
wait $p; r=$?; echo "exit $r $(date +%T) lowest disk $low now $(disk)"; exit $r
