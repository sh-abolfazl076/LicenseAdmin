@echo off
net session >nul 2>&1
if errorlevel 1 (
    echo Please right-click this file and choose "Run as administrator".
    pause
    exit /b 1
)
sc stop LicenseAdminService
sc delete LicenseAdminService
pause
