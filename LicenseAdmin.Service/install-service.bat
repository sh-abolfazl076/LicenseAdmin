@echo off
net session >nul 2>&1
if errorlevel 1 (
    echo Please right-click this file and choose "Run as administrator".
    pause
    exit /b 1
)
sc create LicenseAdminService binPath= "\"%~dp0LicenseAdmin.Service.exe\"" start= delayed-auto DisplayName= "LicenseAdmin API Service"
sc failure LicenseAdminService reset= 86400 actions= restart/5000/restart/30000/restart/60000
sc start LicenseAdminService
pause
