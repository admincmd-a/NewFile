@echo off
setlocal
cd /d "%~dp0"

rem NSIS compiler path (edit if yours differs)
set "MAKENSIS=H:\PF\X32\NSIS_3.12\makensis.exe"

if not exist "%MAKENSIS%" (
    echo NSIS compiler not found: %MAKENSIS%
    exit /b 1
)

echo [1/2] dotnet publish (Release / win-x64 / framework-dependent) ...
dotnet publish "NewFile++.csproj" -c Release -r win-x64 -o "publish" --self-contained false
if errorlevel 1 goto :err

echo [2/2] makensis ...
"%MAKENSIS%" "%~dp0NewFile++.nsi"
if errorlevel 1 goto :err

echo.
echo Done: %~dp0NewFile++_setup.exe
exit /b 0

:err
echo.
echo Build failed.
exit /b 1
