@echo off
REM Creates and seeds all three databases on SQL Server LocalDB.
REM Safe to run again: it resets the databases to the test data.
cd /d "%~dp0"

echo Creating TajDB...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "TajRegistration\Database\TajDB.sql" || goto :error
echo Creating InsuranceDB...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "InsuranceService\Database\InsuranceDB.sql" || goto :error
echo Creating FitnessDB...
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -i "FitnessService\Database\FitnessDB.sql" || goto :error

echo.
echo All three databases are ready.
pause
exit /b 0

:error
echo.
echo Something went wrong. Check that SQL Server LocalDB is installed,
echo or run the three .sql files from Visual Studio instead (see README.md).
pause
exit /b 1
