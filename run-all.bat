@echo off
setlocal enabledelayedexpansion
REM ============================================================
REM  HRM - Run entire system (Dynamic Wait / Event-Driven)
REM  Location: Place this file at the root of HRM_Assignment_BE\
REM ============================================================

REM ========================[CONFIG]============================
set "MAX_RETRIES=30"         & REM <--- Maximum retry attempts (30 x 2s = max 60s timeout)
set "POLL_INTERVAL=2"        & REM <--- Check frequency (seconds)
set "GATEWAY_PORT=5000"      & REM <--- API Gateway Port

REM List of Ports to validate (separated by space)
set "PORTS=5001 5002 5003 5004"
REM ============================================================

REM ======================[DO NOT TOUCH]========================

cd /d "%~dp0src"

echo [1/4] Starting Infrastructure (Postgres + RabbitMQ)...
docker compose up -d
if errorlevel 1 (
    echo [!] Failed to start Docker - Please ensure Docker Desktop is running.
    pause
    exit /b
)

echo.
echo [2/4] Building solution once...
dotnet build HRM.Assignment.Microservices.slnx
if errorlevel 1 (
    echo [!] Build failed - fix the compile errors above, then run this script again.
    pause
    exit /b
)

echo.
echo [3/4] Starting Services (Each in a new window)...
start "HRM Identity :5001"    cmd /k dotnet run --no-build --project Services/Identity/HRM.Assignment.Identity.API
start "HRM Horse :5003"      cmd /k dotnet run --no-build --project Services/Horse/HRM.Assignment.Horse.API
start "HRM Racing :5002"      cmd /k dotnet run --no-build --project Services/Racing/HRM.Assignment.Racing.API
start "HRM Prediction :5004" cmd /k dotnet run --no-build --project Services/Prediction/HRM.Assignment.Prediction.API

echo.
echo [4/4] Dynamically polling service status...

set "RETRY_COUNT=1"

:CHECK_LOOP
set "FAILED_SERVICES="
set "ALL_READY=true"

REM Loop through configured PORTS to check if they are LISTENING
for %%P in (%PORTS%) do (
    netstat -ano | findstr /R /C:":%%P .*LISTENING" >nul
    if errorlevel 1 (
        set "ALL_READY=false"
        set "FAILED_SERVICES=!FAILED_SERVICES! [Port:%%P]"
    )
)

REM If all services are listening, launch Gateway immediately
if "!ALL_READY!"=="true" goto START_GATEWAY

REM Retrying logic
if !RETRY_COUNT! LSS %MAX_RETRIES% (
    echo [Attempt !RETRY_COUNT!/%MAX_RETRIES%] Waiting for services: !FAILED_SERVICES! ...
    set /a RETRY_COUNT+=1
    timeout /t %POLL_INTERVAL% /nobreak >nul
    goto CHECK_LOOP
) else (
    echo.
    echo ============================================================
    echo [NG] TIMEOUT - SYSTEM STARTUP FAILED
    echo The following services failed or took too long to start:
    echo !FAILED_SERVICES!
    echo ============================================================
    echo [!] Cannot start API Gateway due to missing dependencies.
    pause
    exit /b
)

:START_GATEWAY
echo.
echo [+] All core services are UP and LISTENING! Launching API Gateway immediately...
start "HRM Gateway :%GATEWAY_PORT%"    cmd /k dotnet run --no-build --project ApiGateways/HRM.Assignment.ApiGateway

echo.
echo ============================================================
echo System startup sequence completed.
echo    Gateway     : http://localhost:%GATEWAY_PORT%
echo    RabbitMQ UI : http://localhost:15672  (guest/guest)
echo Shutdown system: run stop-all.bat
echo ============================================================