@echo off
setlocal
echo Se va a crear la base DB_FARMASIL con datos de PRUEBA.
echo Si ya existe una, se BORRA con todo lo que se registro en ella.
echo.
set "RESPUESTA="
set /p "RESPUESTA=Escribe CREAR para continuar: "
if /i not "%RESPUESTA%"=="CREAR" (
    echo No se cambio nada.
    goto fin
)
echo.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0database\recrear.ps1" -ConfiarCertificado
if errorlevel 1 goto error
echo.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0database\dar_acceso.ps1"
if errorlevel 1 goto error
goto fin
:error
echo.
echo Algo fallo. Lee el mensaje de arriba antes de seguir.
:fin
echo.
pause
