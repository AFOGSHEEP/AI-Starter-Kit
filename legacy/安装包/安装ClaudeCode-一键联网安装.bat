@echo off
setlocal
title Install Claude Code - ONLINE (pre-check + auto fix)
echo ============================================================
echo   Install Claude Code - ONLINE edition  (installer v2.0)
echo ------------------------------------------------------------
echo   What it does now:
echo     STEP A. Pre-check: Node.js version, npm, PATH, disk space,
echo             network / npm mirror, existing claude install.
echo     STEP B. If something is missing it TELLS you first, then
echo             installs it FOR you automatically (Node.js included)
echo             - you no longer need to click the msi by hand.
echo     STEP C. Install Claude Code, then verify it really works.
echo   Needs internet. Uses the China mirror (registry.npmmirror.com).
echo   Keep this window open until it prints DONE.
echo ============================================================
echo.
cd /d "%~dp0"
set "PS1=scripts\install-cc.ps1"
if not exist "%PS1%" set "PS1=%~dp0scripts\install-cc.ps1"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%PS1%" -Mode Online
if errorlevel 9009 (
  echo.
  echo [X] Cannot start PowerShell on this computer.
  echo     Read the install guide txt in this folder, section "Plan C",
  echo     for pure manual steps that always work.
  pause
)
endlocal
