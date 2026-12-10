@echo off
REM ------------------------------------------------------------
REM  Creates the M1DB2026 database on SQL Server Express.
REM  Double-click this file. Requires "sqlcmd" (installed with
REM  SQL Server Express / SSMS). If it fails, open
REM  M1DB2026_Setup.sql in SSMS and press Execute (F5) instead.
REM ------------------------------------------------------------
cd /d "%~dp0"
echo Running M1DB2026_Setup.sql on localhost\SQLEXPRESS ...
sqlcmd -S localhost\SQLEXPRESS -E -b -i "M1DB2026_Setup.sql"
if errorlevel 1 (
    echo.
    echo [FAILED] Could not run the script. Check that SQL Server Express is
    echo installed and running, or run the .sql file manually in SSMS.
) else (
    echo.
    echo [OK] Database ready. Now open 2_Application\Subin Management System.exe
)
pause
