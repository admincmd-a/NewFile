@echo off
setlocal EnableExtensions
chcp 65001
:: 切换到脚本所在目录
cd /d "%~dp0"

rem 载入配置文件
call env.cmd

rem 检查变量是否成功载入（防呆设计）
if not defined MAKENSIS (
    echo [ERROR] 配置文件未正确加载，或者 MAKENSIS 变量为空。
    goto :FAIL
)


rem NSIS compiler path (edit if yours differs)
set "MAKENSIS=H:\PF\X32\NSIS_3.12\makensis.exe"

:: 检查编译器是否存在
if not exist "%MAKENSIS%" (
    echo [ERROR] MakeNSIS not found at: %MAKENSIS%
    goto :FAIL
)

echo ========================================
echo Building NSIS Installer...
echo ========================================
pushd ..
call "%~dp0build-nsis.cmd"

:: 检查 ERROR

if %errorlevel% neq 0 (
    echo [ERROR] NSIS build failed!
    popd
    goto :FAIL
)
popd

echo ========================================
echo Building MSI Installer...
echo ========================================
pushd "%~dp0"
call build-msi.cmd
if %errorlevel% neq 0 (
    echo [ERROR] MSI build failed!
    popd
    goto :FAIL
)
popd

echo.
echo ========================================
echo [SUCCESS] All builds completed successfully!
echo ========================================
exit /b 0

:FAIL
echo.
echo ========================================
echo [BUILD FAILED] Please check the logs above.
echo ========================================
:: 如果是在 IDE 或终端里跑，加个 pause 让你看清报错
if not defined NO_PAUSE pause
exit /b %errorlevel%