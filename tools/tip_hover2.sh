#!/bin/sh
# Tooltip hover proof (v3): enter the game through Load Game (verified coords
# from the 1280x720 menu: Load Game 640,406; first save entry 640,394), open
# the settler window by clicking a settler, hover an inventory row (Mass hint
# must appear), move off the rows inside the window (hint must disappear).
# Shots after every step; the md5s say which click did anything.
# Pitfalls learned: no window manager on :92 -> xdotool windowfocus is
# mandatory (window has no _NET_WM_PID and the title search is flaky, so take
# the window from xwininfo -root -children); xdotool/import need DISPLAY=:92;
# the launcher shim FORKS the player, so kill the player pid, not $!.
set -x
S="/home/ma39ks/Документы/Craft Anything/game/app/shots"
export DISPLAY=:92
cd "/home/ma39ks/Документы/Craft Anything/game/app/Build"
rm -f "$S"/tipv2_*.png
BEFORE=$(xwininfo -root -children -display :92 2>/dev/null | sed -n 's/^ *\(0x[0-9a-f]*\) .*/\1/p' | sort -u)
./Game.x86_64 > "$S/tipv2.console.log" 2>&1 &
for i in $(seq 1 60); do
    AFTER=$(xwininfo -root -children -display :92 2>/dev/null | sed -n 's/^ *\(0x[0-9a-f]*\) .*/\1/p' | sort -u)
    W=$(comm -13 <(echo "$BEFORE") <(echo "$AFTER") | head -1)
    [ -n "$W" ] && break
    sleep 2
done
echo "WINDOW=$W"
xdotool windowfocus "$W"
sleep 8
import -window root "$S/tipv3_0_menu.png"
xdotool mousemove 640 406 click 1; sleep 4          # Load Game
import -window root "$S/tipv3_1_load.png"
xdotool mousemove 640 394 click 1                   # New Settlement entry
for i in $(seq 1 16); do sleep 5; done              # world load
import -window root "$S/tipv3_3_ingame.png"
for pt in "640 360" "600 340" "680 380" "640 300" "560 360"; do
    xdotool mousemove $pt click 1; sleep 3
    import -window root "$S/tipv3_4_sel_${pt% *}_${pt#* }.png"
done
sleep 3
import -window root "$S/tipv3_5_window.png"
xdotool mousemove 820 128; sleep 2                  # inventory row 1 label
import -window root "$S/tipv3_A_hover.png"
xdotool mousemove 700 350; sleep 2                  # inside window, off rows
import -window root "$S/tipv3_B_off.png"
pkill -x Game.real 2>/dev/null
echo TIPV3_DONE