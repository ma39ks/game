#!/bin/bash
# Issue #1 discriminators under wine: v1 = census only, v4 = mapCamera disabled.
cd "$(dirname "$0")/../Build.Windows" || exit 1
for V in "$@"; do
  pkill -f "Build[.]Windows/Game.exe" 2>/dev/null
  wineserver -k 2>/dev/null; sleep 3
  wine cmd /c exit >/dev/null 2>&1; sleep 2
  rm -f "/tmp/wv$V.png" "/tmp/wv$V.log"
  TNS_WMAP=$V DISPLAY=:92 timeout 420 wine Game.exe --screenshot "/tmp/wv$V.png" -logFile "/tmp/wv$V.log" >/dev/null 2>&1
  echo "V=$V exit=$? size=$(stat -c %s /tmp/wv$V.png 2>/dev/null)"
done