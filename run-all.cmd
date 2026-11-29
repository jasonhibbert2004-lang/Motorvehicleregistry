@echo off
REM Starts the Insurance service, the Fitness service and the TAJ website,
REM each in its own window, then opens the website in the browser.
cd /d "%~dp0"

start "Insurance Service (5002)" cmd /k dotnet run --project InsuranceService --launch-profile https
start "Fitness Service (5003)" cmd /k dotnet run --project FitnessService --launch-profile https
start "TAJ Website (5001)" cmd /k dotnet run --project TajRegistration --launch-profile https

echo Waiting for the apps to start...
timeout /t 15 /nobreak >nul
start https://localhost:5001
