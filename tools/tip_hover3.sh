#!/bin/sh
# Tooltip debug probe (v4): load New Settlement, open the settler window
# (INVENTORY button on the command bar), hover the Light Boots row, then move
# off the rows inside the window. The debug build draws a MASS:/STUCK: plate
# next to the cursor whenever GUI.tooltip starts with "mass".
set -x
S="/home/ma39ks/Документы/Craft Anything/game/app/shots"
export DISPLAY=:92
cd "/home/ma39ks/Документы/Craft Anything/game/app/Build"
rm -f "$S"/tipdbg_*.png
BEFORE=$(xwininfo -root -children -display :92 2>/dev/null | sed -n 's/^ *\(0x[0-9a-f]*\) .*/\1/p' | sort -u)
./Game.x86_64 > "$S/tipdbg.console.log" 2>&1 &
for i in $(seq 1 60); do
    AFTER=$(xwininfo -root -children -display :92 2>/dev/null | sed -n 's/^ *\(0x[0-9a-f]*\) .*/\1/p' | sort -u)
    W=$(comm -13 <(echo "$BEFORE") <(echo "$AFTER") | head -1)
    [ -n "$W" ] && break
    sleep 2
done
echo "WINDOW=$W"
xdotool windowfocus "$W"
sleep 8
xdotool mousemove 640 406 click 1; sleep 4          # Load Game
xdotool mousemove 640 394 click 1                   # New Settlement
for i in $(seq 1 16); do sleep 5; done              # world load
xdotool mousemove 1036 674 click 1; sleep 4         # INVENTORY tab button
xdotool mousemove 480 380; sleep 2                  # Light Boots row
import -window root "$S/tipdbg_A_hover.png"
xdotool mousemove 700 350; sleep 2                  # off rows, inside window
import -window root "$S/tipdbg_B_off.png"
pkill -x Game.real 2>/dev/null
echo TIPDBG_DONE