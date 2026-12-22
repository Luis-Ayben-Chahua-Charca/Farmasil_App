@echo off
call "%~dp0Comprobar-control-de-aplicaciones.cmd"
if errorlevel 1 exit /b 1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0instalar.ps1" -SoloComprobar -Pausar
