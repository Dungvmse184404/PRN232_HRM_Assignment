@echo off
REM ============================================================
REM  HRM - Dung toan bo he thong (service + gateway + ha tang)
REM  Vi tri: dat file nay o goc HRM_Assignment_BE\
REM ============================================================
cd /d "%~dp0src"

echo [1/2] Dung cac service .NET (Identity/Horse/Racing/Prediction/Gateway)...
taskkill /FI "WINDOWTITLE eq HRM Identity*"   /T /F >nul 2>&1
taskkill /FI "WINDOWTITLE eq HRM Horse*"      /T /F >nul 2>&1
taskkill /FI "WINDOWTITLE eq HRM Racing*"     /T /F >nul 2>&1
taskkill /FI "WINDOWTITLE eq HRM Prediction*" /T /F >nul 2>&1
taskkill /FI "WINDOWTITLE eq HRM Gateway*"    /T /F >nul 2>&1

echo [2/2] Dung ha tang (Postgres + RabbitMQ)...
docker compose stop

echo.
echo Da dung toan bo. Du lieu DB/queue van duoc giu (container chi bi stop).
echo   - Xoa sach data DB/queue : docker compose down -v   (chay trong thu muc src\)
echo   - Neu con service chay   : dong cac cua so "HRM ..." hoac  taskkill /F /IM dotnet.exe
