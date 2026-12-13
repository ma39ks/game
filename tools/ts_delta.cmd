@echo off
set LOG=Z:\delta_test.log
echo == DELTA TEST %DATE% %TIME% >> %LOG%
ver >> %LOG% 2>&1
set /p GD=<C:\tns\gamedir.txt
echo GD=%GD% >> %LOG%
type "%GD%version.txt" >> %LOG% 2>&1
dir "%GD%" >> %LOG% 2>&1
robocopy Z:\win111 "%GD%" /E /XD update saves >> %LOG% 2>&1
> "%GD%version.txt" echo 1.0.0
taskkill /IM Game.exe /F >> %LOG% 2>&1
set TNS_UPDATE_AUTO=1
start "" /D "%GD%" "%GD%Game.exe"
echo LAUNCHED %TIME% >> %LOG%
ping -n 150 127.0.0.1 >nul
echo == AFTER 150s == >> %LOG%
type "%GD%version.txt" >> %LOG% 2>&1
dir "%GD%update" >> %LOG% 2>&1
type "%GD%\.ts_update_swap.log" 2>nul >> %LOG% 2>&1
echo GDONE >> %LOG%
powershell -NoProfile -Command "(New-Object Net.WebClient).UploadFile('http://192.168.0.141:8899/delta_test.log','%LOG%')" >> %LOG% 2>&1