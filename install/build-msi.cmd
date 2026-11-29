@echo off
setlocal
chcp 65001
cd /d "%~dp0"

rem 建议用“管理员身份”运行，以便自动安装 WiX 以及生成按机器安装的 MSI
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-msi.ps1" %*

exit /b %errorlevel%
