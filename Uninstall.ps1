# ============================================================
#  NewFile++ 卸载脚本
#   * 需要管理员权限（删除 Program Files 与 HKLM 注册表）。
# ============================================================

$ErrorActionPreference = 'Continue'

# ---------------- 管理员权限检查 ----------------
$IsAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole(
    [Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $IsAdmin) {
    Write-Error '请以管理员身份运行本脚本（删除 Program Files 与 HKLM 注册表需要管理员权限）。'
    exit 1
}

# ---------------- 可配置项 ----------------
$AppName = 'NewFile++'
$AppGuid = '{38A86434-51DA-465D-81DB-FC127F64BBAA}'

# 安装目录 = $PROGRAMFILES64\NewFile++
if ($env:ProgramW6432) {
    $ProgramFiles64 = $env:ProgramW6432
} else {
    $ProgramFiles64 = $env:ProgramFiles
}
$InstallDir = Join-Path $ProgramFiles64 $AppName

# ---------------- 1) 开始菜单快捷方式（用户 + 所有用户，两处都清） ----------------
$ProgramsDirs = @(
    [Environment]::GetFolderPath([Environment+SpecialFolder]::CommonPrograms)   # 所有用户
    [Environment]::GetFolderPath([Environment+SpecialFolder]::Programs)         # 当前用户
)

foreach ($dir in $ProgramsDirs) {
    $lnkPath = Join-Path $dir (Join-Path $AppName "$AppName.lnk")
    if (Test-Path -LiteralPath $lnkPath) {
        Remove-Item -LiteralPath $lnkPath -Force
    }

    $folderPath = Join-Path $dir $AppName
    if ((Test-Path -LiteralPath $folderPath) -and -not (Get-ChildItem -LiteralPath $folderPath -Force)) {
        Remove-Item -LiteralPath $folderPath -Force
    }
}

# ---------------- 2) 安装目录（整个目录递归删除） ----------------
# 先切到临时目录，避免当前目录位于安装目录内导致删除失败
Set-Location $env:TEMP

if (Test-Path -LiteralPath $InstallDir) {
    Remove-Item -LiteralPath $InstallDir -Recurse -Force
}

# ---------------- 3) 注册表清理（64 位视图，对应 SetRegView 64） ----------------
$RegKeys = @(
    # 添加/删除程序
    "HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\$AppName"

    # 运行时创建的注册表项
    'HKLM:\Software\Classes\.new_file_occupancy'
    'HKCU:\Software\Classes\.new_file_occupancy'
    "HKLM:\Software\Classes\directory\background\shell\$AppName"
    "HKCU:\Software\Classes\directory\background\shell\$AppName"
    'HKLM:\Software\Classes\xyz.admincmd.NewFile.occupancy'
    'HKCU:\Software\Classes\xyz.admincmd.NewFile.occupancy'
    'HKCU:\Software\xyz.admincmd.newfile'

    # 控制面板入口
    "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\ControlPanel\NameSpace\$AppGuid"
    "HKLM:\Software\Classes\CLSID\$AppGuid"
)

foreach ($key in $RegKeys) {
    if (Test-Path -Path $key) {
        Remove-Item -Path $key -Recurse -Force
    }
}

Write-Host ''
Write-Host '卸载完成。' -ForegroundColor Green
Write-Host ''
