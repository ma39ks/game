#!/bin/sh
# Menu flow driver for issue #1 repro: main menu -> New Game -> Small -> world
# map -> 2D. Shots after every step; coords from the 1280x720 menu (Load Game
# 640,406 verified by tip_hover v3, button pitch 22px upward) and from code
# (map size buttons y=370; 2D button 221,131).
set -x
S="/home/ma39ks/Документы/Craft Anything/game/app/shots/issues"
export DISPLAY=:92
cd "/home/ma39ks/Документы/Craft Anything/game/app/Build"
rm -f "$S"/f0_*.png "$S"/f1_*.png "$S"/f2_*.png "$S"/f3_*.png
BEFORE=$(xwininfo -root -children -display :92 2>/dev/null | sed -n 's/^ *\(0x[0-9a-f]*\) .*/\1/p' | sort -u)
./Game.x86_64 > "$S/f0.console.log" 2>&1 &
for i in $(seq 1 60); do
    AFTER=$(xwininfo -root -children -display :92 2>/dev/null | sed -n 's/^ *\(0x[0-9a-f]*\) .*/\1/p' | sort -u)
    W=$(comm -13 <(echo "$BEFORE") <(echo "$AFTER") | head -1)
    [ -n "$W" ] && break
    sleep 2
done
echo "WINDOW=$W"
xdotool windowfocus "$W"
sleep 8
import -window root "$S/f0_menu.png"
xdotool mousemove 640 358 click 1; sleep 4        # New Game
import -window root "$S/f1_new.png"
xdotool mousemove 565 418 click 1; sleep 4        # Confirm name
import -window root "$S/f2_size.png"
xdotool mousemove 525 418 click 1; sleep 4        # Yes (overwrite existing save)
import -window root "$S/f2b_size.png"
xdotool mousemove 508 370 click 1; sleep 8        # Small
import -window root "$S/f3_map.png"
xdotool mousemove 221 131 click 1; sleep 4        # 2D
import -window root "$S/f4_2d.png"
xdotool mousemove 300 300; sleep 2
import -window root "$S/f4b_2d.png"
pkill -x Game.real 2>/dev/null
echo FLOW_DONE