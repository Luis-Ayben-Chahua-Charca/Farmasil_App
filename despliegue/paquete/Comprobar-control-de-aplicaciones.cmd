@echo off
rem Lo llaman los pasos 1 y 3. Se comprueba aqui, y no en instalar.ps1, porque ese control tambien limita PowerShell.
rem Valores de Microsoft: 0 desactivado, 1 activado, 2 en evaluacion.
setlocal
set "ESTADO="
for /f "tokens=3" %%V in ('%SystemRoot%\System32\reg.exe query "HKLM\SYSTEM\CurrentControlSet\Control\CI\Policy" /v VerifiedAndReputablePolicyState 2^>nul') do set "ESTADO=%%V"
if "%ESTADO%"=="0x1" goto activado
if "%ESTADO%"=="0x2" goto evaluacion
exit /b 0

:evaluacion
echo AVISO: el "Control inteligente de aplicaciones" de Windows esta en EVALUACION.
echo FARMASIL funciona ahora, pero dejaria de abrir si Windows lo activa mas adelante.
echo Lee "Control inteligente de aplicaciones" en LEEME.txt.
echo.
exit /b 0

:activado
echo El "Control inteligente de aplicaciones" de Windows esta ACTIVADO en este equipo.
echo Bloquea los programas sin firma digital, como FARMASIL. No se cambio nada.
echo Lee "Control inteligente de aplicaciones" en LEEME.txt antes de seguir.
echo.
pause
exit /b 1
