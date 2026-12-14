#!/bin/sh
# Menu flow driver for issue #1 repro: main menu -> New Game -> Small -> world
# map -> 2D. Shots after every step; coords from the 1280x720 menu (Load Game
# 640,406 verified by tip_hover v3, button pitch 22px upward) and from code
# (map size buttons y=370; 2D button 221,131).
set -x
S="/home/ma39ks/Документы/Craft Anything/game/app/shots/issues"
export DISPLAY=:92
cd "/home/ma39ks/Документы/Craft Anything/game/app/Build.Windows"
rm -f "$S"/f0_*.png "$S"/f1_*.png "$S"/f2_*.png "$S"/f3_*.png
BEFORE=$(xwininfo -root -children -display :92 2>/dev/null | sed -n 's/^ *\(0x[0-9a-f]*\) .*/\1/p' | sort -u)
wineserver -k 2>/dev/null; sleep 3
wine cmd /c exit >/dev/null 2>&1; sleep 2   # cold-start prewarm: a fresh, idle wineserver
wine Game.exe > "$S/f0.console.log" 2>&1 &
for i in $(seq 1 60); do
    W=$(xwininfo -root -children -display :92 2>/dev/null | grep "Timber and Stone" | sed -n 's/^ *\(0x[0-9a-f]*\) .*/\1/p' | head -1)
    [ -n "$W" ] && break
    sleep 2
done
echo "WINDOW=$W"
xdotool windowfocus "$W"
sleep 8
import -window root "$S/w0_menu.png"
xdotool mousemove 590 388 click 1; sleep 4        # New Game (wine menu offset)
import -window root "$S/w1_new.png"
xdotool mousemove 515 448 click 1; sleep 4        # Confirm name
import -window root "$S/w2_size.png"
xdotool mousemove 475 448 click 1; sleep 4        # Yes (overwrite existing save)
import -window root "$S/w2b_size.png"
xdotool mousemove 458 400 click 1; sleep 8        # Small
import -window root "$S/w3_map.png"
xdotool mousemove 171 161 click 1; sleep 4        # 2D
import -window root "$S/w4_2d.png"
xdotool mousemove 300 300; sleep 2
import -window root "$S/w4b_2d.png"
pkill -x Game.exe 2>/dev/null; sleep 3; wineserver -k 2>/dev/null
echo FLOW_DONE