#!/bin/sh
# Tooltip hover proof for the mass-tooltip fix (13.12 user report):
# menu -> new game -> in-game -> open settler window -> hover an inventory
# row (Mass hint must appear) -> move mouse inside the window off the rows
# (hint must disappear). Screenshots under DISPLAY=:92, 1280x720.
set -x
S="/home/ma39ks/Документы/Craft Anything/game/app/shots"
D=:92
export DISPLAY=$D
cd "/home/ma39ks/Документы/Craft Anything/game/app/Build"
./Game.x86_64 > "$S/tip.console.log" 2>&1 &
GP=$!
# wait for the window to exist (by pid — the title is not guaranteed to match)
for i in $(seq 1 60); do
    W=$(xdotool search --pid $GP | head -1)
    [ -z "$W" ] && W=$(xdotool search --name "Timber and Stone" | head -1)
    [ -n "$W" ] && break
    sleep 2
done
echo "WINDOW=$W"
xdotool windowfocus "$W"
sleep 5
import -window root "$S/tip_0_menu.png"
# menu flow (1280x720 = half of the 2560-era coords in the skill)
xdotool mousemove 640 180 click 1; sleep 3          # New Game
import -window root "$S/tip_1_newgame.png"
xdotool mousemove 597 207 click 1; sleep 3          # Confirm
xdotool mousemove 574 185 click 1; sleep 3          # map size Small
xdotool mousemove 604 461 click 1; sleep 3          # Selected Location Confirm
xdotool mousemove 592 96  click 1; sleep 3          # Settle Here
xdotool mousemove 599 323 click 1; sleep 3          # Start Game
# in-game world load
sleep 60
import -window root "$S/tip_2_ingame.png"
# select a settler: click near screen centre (wagon area), retry a bit
for x in 640 620 660 600 680; do
    for y in 360 340 380; do
        xdotool mousemove $x $y click 1
        sleep 2
        import -window root "$S/tip_3_click_${x}_${y}.png"
        # settler window open? its title bar sits at y=40..64 centred
        break 2
    done
done
sleep 3
import -window root "$S/tip_4_window.png"
# hover first inventory row label (window at x=288,y=40; rows at 772,116)
xdotool mousemove 820 128; sleep 2
import -window root "$S/tip_A_hover.png"
# mouse inside the window, off every mass label
xdotool mousemove 700 350; sleep 2
import -window root "$S/tip_B_off.png"
kill $GP 2>/dev/null
echo TIP_DONE