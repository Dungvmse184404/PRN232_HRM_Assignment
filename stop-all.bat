@echo off
REM ============================================================
REM  HRM - Stop entire system (service + gateway + infrastructure)
REM  Location: place this file at the root of HRM_Assignment_BE\
REM ============================================================
cd /d "%~dp0src"

echo [1/3] Stopping dotnet processes of the project (Identity/Horse/Racing/Prediction/Gateway)...
echo        (searched by command line, independent of window title - works even when
echo        Windows Terminal is default, where filtering by WINDOWTITLE often fails)
powershell -NoProfile -ExecutionPolicy Bypass -Command "$projects = @('HRM.Assignment.Identity.API','HRM.Assignment.Horse.API','HRM.Assignment.Racing.API','HRM.Assignment.Prediction.API','HRM.Assignment.ApiGateway'); $procs = Get-CimInstance Win32_Process | Where-Object { $_.Name -eq 'dotnet.exe' -and $_.CommandLine } | Where-Object { $cmd = $_.CommandLine; ($projects | Where-Object { $cmd -like ('*' + $_ + '*') }).Count -gt 0 }; if (-not $procs -or $procs.Count -eq 0) { Write-Host '  (no running dotnet processes found for this project)' } else { foreach ($proc in $procs) { Write-Host ('  Stopping dotnet.exe PID=' + $proc.ProcessId + ' -> ' + $proc.CommandLine); $parent = Get-CimInstance Win32_Process | Where-Object { $_.ProcessId -eq $proc.ParentProcessId }; Stop-Process -Id $proc.ProcessId -Force -ErrorAction SilentlyContinue; if ($parent -and $parent.Name -eq 'cmd.exe') { Write-Host ('    Closing parent cmd.exe window PID=' + $parent.ProcessId); Stop-Process -Id $parent.ProcessId -Force -ErrorAction SilentlyContinue } } }"

echo.
echo [2/3] Cleaning up remaining "HRM ..." windows (best-effort, only effective if
echo        running via classic conhost, not Windows Terminal)...
taskkill /FI "WINDOWTITLE eq HRM Identity*"   /T /F >nul 2>&1
taskkill /FI "WINDOWTITLE eq HRM Horse*"      /T /F >nul 2>&1
taskkill /FI "WINDOWTITLE eq HRM Racing*"     /T /F >nul 2>&1
taskkill /FI "WINDOWTITLE eq HRM Prediction*" /T /F >nul 2>&1
taskkill /FI "WINDOWTITLE eq HRM Gateway*"    /T /F >nul 2>&1

echo.
echo [3/3] Stopping infrastructure (Postgres + RabbitMQ)...
docker compose stop

echo.
echo ============================================================
echo System stopped completely. DB/queue data is preserved (containers stopped only).
echo    - Clear all DB/queue data : docker compose down -v   (run inside src\ directory)
echo    - If "HRM ..." windows still remain (e.g., Windows Terminal does not auto-close
echo      tabs after inner processes are killed) : close tabs manually, or run
echo      taskkill /F /IM dotnet.exe   (Note: this command stops ALL dotnet processes
echo      running on the machine, including other projects - use only when safe)
echo ============================================================