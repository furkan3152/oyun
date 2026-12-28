#!/bin/bash
# unity.sh <log> <args...>: waits for memory, starts the Editor without any secret in its environment, stops it when the disk gets short
A=/tmp/ow-work/apk; U=/root/Unity/Hub/Editor/6000.7.1f1/Editor/Unity; log=$1; shift
for i in $(seq 1 1400); do m=$(free -m | awk '/^Mem/{print $7}'); [ $m -ge ${NEED:-4500} ] && sleep 6 && [ $(free -m | awk '/^Mem/{print $7}') -ge ${NEED:-4500} ] && break; sleep 5; done
echo "start $(date +%T) mem $m disk $(df -m / | awk 'END{print $4}')"
E=(HOME=/root PATH=$PATH LANG=C.UTF-8 TMPDIR=$A/tmp)
for v in HTTPS_PROXY HTTP_PROXY https_proxy http_proxy NO_PROXY no_proxy SSL_CERT_FILE SSL_CERT_DIR JAVA_TOOL_OPTIONS _JAVA_OPTIONS CURL_CA_BUNDLE NODE_EXTRA_CA_CERTS OW_BOT OW_LAYOUT OW_REPO OW_LAYOUT_NEXT DISPLAY; do [ -n "${!v}" ] && E+=("$v=${!v}"); done
setsid env -i "${E[@]}" nice -n 10 ${WRAP} $U -batchmode -projectPath $A/game "$@" -logFile $log & p=$!
low=999999
while kill -0 $p 2>/dev/null; do f=$(df -m / | awk 'END{print $4}'); [ $f -lt $low ] && low=$f; if [ $f -lt ${FLOOR:-1100} ]; then echo "DISK SHORT $f, stopping"; kill -9 -- -$p; fi; [ $(awk '/MemAvailable/{print int($2/1024)}' /proc/meminfo) -lt 1500 ] && { echo "MEMORY SHORT, stopping"; kill -9 -- -$p; }; sleep .3; done
wait $p; echo "exit $? $(date +%T) lowest disk $low now $(df -m / | awk 'END{print $4}')"
