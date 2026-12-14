@echo off
chcp 65001 >nul
title He thong van bang so
cd /d "%~dp0"
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Chua cai .NET SDK. Tai tai: https://dotnet.microsoft.com/download
  pause
  exit /b 1
)
echo Dang chay he thong... Trinh duyet se tu mo tai http://localhost:5242
echo Nhan Ctrl+C de dung.
dotnet run --launch-profile http
pause