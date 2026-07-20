@echo off
setlocal enabledelayedexpansion
REM ============================================================
REM  HRM - Run entire system
REM  Location: Place this file at the root of HRM_Assignment_BE\
REM ============================================================

REM ========================[CONFIG]============================
set "MAX_RETRIES=5"          & REM <--- Maximum retry attempts (24 x RETRY_DELAY = ~2 min; first run builds 4 services so keep this generous)
set "RETRY_DELAY=5"          & REM <--- Delay between each retry (in seconds)
set "INITIAL_DELAY=15"       & REM <--- Initial waiting time before validating ports (in seconds)
set "DB_WAIT=3"              & REM <--- Wait after 'docker compose up' so Postgres/RabbitMQ can accept connections (avoids startup MigrateAsync crash)
set "GATEWAY_PORT=5000"      & REM <--- API Gateway Port

REM List of Ports to validate (separated by space)
set "PORTS=5001 5002 5003 5004"
REM ============================================================

REM ======================[DO NOT TOUCH]========================

cd /d "%~dp0src"

echo [1/3] Starting Infrastructure (Postgres + RabbitMQ)...
docker compose up -d
if errorlevel 1 (
    echo [!] Failed to start Docker - Please ensure Docker Desktop is running.
    pause
    exit /b
)

echo.
echo Waiting %DB_WAIT% seconds for Postgres/RabbitMQ to accept connections...
timeout /t %DB_WAIT% /nobreak >nul

echo.
echo [1.5/3] Building solution once (avoids parallel build races/file locks on shared
echo         BuildingBlocks.* projects when the 4 windows below build at the same time)...
dotnet build HRM.Assignment.Microservices.slnx
if errorlevel 1 (
    echo [!] Build failed - fix the compile errors above, then run this script again.
    pause
    exit /b
)

echo.
echo [2/3] Starting Services (Each in a new window)...
start "HRM Identity :5001"   cmd /k dotnet run --no-build --project Services/Identity/HRM.Assignment.Identity.API
start "HRM Horse :5003"      cmd /k dotnet run --no-build --project Services/Horse/HRM.Assignment.Horse.API
start "HRM Racing :5002"     cmd /k dotnet run --no-build --project Services/Racing/HRM.Assignment.Racing.API
start "HRM Prediction :5004" cmd /k dotnet run --no-build --project Services/Prediction/HRM.Assignment.Prediction.API

echo.
echo Waiting %INITIAL_DELAY% seconds for services to initialize before checking status...
timeout /t %INITIAL_DELAY% /nobreak >nul

echo.
echo [3/3] Validating Service Status...

set "RETRY_COUNT=1"

:CHECK_LOOP
set "FAILED_SERVICES="
set "ALL_READY=true"

echo --- Verification Attempt !RETRY_COUNT!/%MAX_RETRIES% ---

REM Loop through configured PORTS to check status
for %%P in (%PORTS%) do (
    netstat -ano | findstr /R /C:":%%P .*LISTENING" >nul
    if errorlevel 1 (
        set "ALL_READY=false"
        set "FAILED_SERVICES=!FAILED_SERVICES! [Port:%%P]"
    )
)

REM If all services are ready, proceed to start Gateway
if "!ALL_READY!"=="true" goto START_GATEWAY

REM Check if retry budget is available
if !RETRY_COUNT! LSS %MAX_RETRIES% (
    echo [x] Some services are not ready yet. Retrying in %RETRY_DELAY% seconds...
    echo.
    set /a RETRY_COUNT+=1
    timeout /t %RETRY_DELAY% /nobreak >nul
    goto CHECK_LOOP
) else (
    echo.
    echo ============================================================
    echo [NG] TIMEOUT - SYSTEM STARTUP FAILED
    echo The following services failed or are starting too slow:
    echo !FAILED_SERVICES!
    echo ============================================================
    echo [!] Cannot start API Gateway due to missing dependencies.
    pause
    exit /b
)

:START_GATEWAY
echo.
echo [+] All core services are ready. Starting API Gateway...
start "HRM Gateway :%GATEWAY_PORT%"    cmd /k dotnet run --no-build --project ApiGateways/HRM.Assignment.ApiGateway

echo.
echo ============================================================
echo System startup sequence completed.
echo   Gateway     : http://localhost:%GATEWAY_PORT%
echo   RabbitMQ UI : http://localhost:15672  (guest/guest)
echo Shutdown system: run down-all.bat
echo ============================================================