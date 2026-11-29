@echo off
chcp 65001 >nul
setlocal EnableExtensions
cd /d "%~dp0"

rem ============================================================
rem  NewFile++ 卸载脚本
rem   * 需要管理员权限（删除 Program Files 与 HKLM 注册表）。
rem ============================================================

rem ---------------- 管理员权限检查 ----------------
net session >nul 2>&1
if errorlevel 1 (
    echo [错误] 请以管理员身份运行本脚本。
    pause
    exit /b 1
)

rem ---------------- 可配置项 ----------------
set "APP_NAME=NewFile++"
set "APP_GUID={38A86434-51DA-465D-81DB-FC127F64BBAA}"

rem 安装目录 = $PROGRAMFILES64\NewFile++
if defined ProgramW6432 (
    set "PROG64=%ProgramW6432%"
) else (
    set "PROG64=%ProgramFiles%"
)
set "INSTALL_DIR=%PROG64%\%APP_NAME%"

rem ---------------- 1) 开始菜单快捷方式（用户 + 所有用户） ----------------
if exist "%APPDATA%\Microsoft\Windows\Start Menu\Programs\%APP_NAME%\%APP_NAME%.lnk" (
    del /f /q "%APPDATA%\Microsoft\Windows\Start Menu\Programs\%APP_NAME%\%APP_NAME%.lnk"
)
if exist "%ProgramData%\Microsoft\Windows\Start Menu\Programs\%APP_NAME%\%APP_NAME%.lnk" (
    del /f /q "%ProgramData%\Microsoft\Windows\Start Menu\Programs\%APP_NAME%\%APP_NAME%.lnk"
)

rem 删除空的快捷方式文件夹
rd "%APPDATA%\Microsoft\Windows\Start Menu\Programs\%APP_NAME%" 2>nul
rd "%ProgramData%\Microsoft\Windows\Start Menu\Programs\%APP_NAME%" 2>nul

rem ---------------- 2) 安装目录（整个目录递归删除） ----------------
rem 先切到临时目录，避免当前目录位于安装目录内导致删除失败
cd /d "%TEMP%"
if exist "%INSTALL_DIR%" rd /s /q "%INSTALL_DIR%"

rem ---------------- 3) 注册表清理（64 位视图，对应 SetRegView 64） ----------------
rem 添加/删除程序
reg delete "HKLM\Software\Microsoft\Windows\CurrentVersion\Uninstall\%APP_NAME%" /f 2>nul

rem 运行时创建的注册表项
reg delete "HKLM\Software\Classes\.new_file_occupancy" /f 2>nul
reg delete "HKCU\Software\Classes\.new_file_occupancy" /f 2>nul
reg delete "HKLM\Software\Classes\directory\background\shell\%APP_NAME%" /f 2>nul
reg delete "HKCU\Software\Classes\directory\background\shell\%APP_NAME%" /f 2>nul
reg delete "HKLM\Software\Classes\xyz.admincmd.NewFile.occupancy" /f 2>nul
reg delete "HKCU\Software\Classes\xyz.admincmd.NewFile.occupancy" /f 2>nul
reg delete "HKCU\Software\xyz.admincmd.newfile" /f 2>nul

rem 控制面板入口
reg delete "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\ControlPanel\NameSpace\%APP_GUID%" /f 2>nul
reg delete "HKLM\Software\Classes\CLSID\%APP_GUID%" /f 2>nul

echo.
echo 卸载完成。
echo.
pause
endlocal
