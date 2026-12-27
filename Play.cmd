@echo off
setlocal
if exist "%~dp0Builds\Web\Offline.html" (
    start "" "%~dp0Builds\Web\Offline.html"
    exit /b
)
if exist "%~dp0Builds\Windows\SameWayTomorrow.exe" (
    start "" "%~dp0Builds\Windows\SameWayTomorrow.exe"
    exit /b
)
start "" "https://xiaohongbushilv.online/sameway/"
