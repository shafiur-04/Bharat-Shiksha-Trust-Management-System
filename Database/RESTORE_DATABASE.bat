@echo off
REM ============================================================================
REM Bharat Shiksha Trust - Database Restoration Script
REM ============================================================================
REM This script will restore all database data automatically
REM ============================================================================

echo.
echo ============================================================================
echo  BHARAT SHIKSHA TRUST - DATABASE RESTORATION
echo ============================================================================
echo.
echo This script will restore:
echo  - Admin users with login credentials
echo  - All 20 scholarships
echo  - All 8 donors with donations
echo  - All 7 students
echo  - All 5 team members
echo.

REM Check if MySQL is installed
where mysql >nul 2>nul
if %errorlevel% neq 0 (
    echo.
    echo ERROR: MySQL is not installed or not in PATH
    echo Please:
    echo 1. Install MySQL
    echo 2. Add MySQL to system PATH
    echo 3. Or manually run the RESTORE_ALL_DATA.sql in MySQL Workbench
    echo.
    pause
    exit /b 1
)

echo.
set /p MYSQL_USER="Enter MySQL Username (default: root): "
if "%MYSQL_USER%"=="" set MYSQL_USER=root

set /p MYSQL_PASS="Enter MySQL Password: "

echo.
echo Restoring database... This may take 1-2 minutes...
echo.

REM Run the restoration script
mysql -u %MYSQL_USER% -p%MYSQL_PASS% < RESTORE_ALL_DATA.sql

if %errorlevel% equ 0 (
    echo.
    echo ============================================================================
    echo  ✅ DATABASE RESTORATION SUCCESSFUL!
    echo ============================================================================
    echo.
    echo Your database has been fully restored with:
    echo  ✅ Admin credentials: admin / admin123
    echo  ✅ 20 Scholarships
    echo  ✅ 8 Donors (₹8,75,000 total)
    echo  ✅ 7 Students
    echo  ✅ 5 Team Members
    echo.
    echo NEXT STEPS:
    echo 1. Restart your ASP.NET application
    echo 2. Navigate to Home page
    echo 3. Click Admin button and login with: admin / admin123
    echo 4. All data should now be visible!
    echo.
) else (
    echo.
    echo ============================================================================
    echo  ❌ RESTORATION FAILED
    echo ============================================================================
    echo.
    echo Please check:
    echo 1. MySQL username and password are correct
    echo 2. MySQL server is running
    echo 3. You have permissions to create/modify databases
    echo.
    echo Manual Alternative:
    echo 1. Open MySQL Workbench
    echo 2. Create new query
    echo 3. Open and run: Database\RESTORE_ALL_DATA.sql
    echo.
)

pause
