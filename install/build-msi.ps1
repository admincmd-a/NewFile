#Requires -Version 5.1
<#
.SYNOPSIS
  为 NewFile++ (.NET WinForms) 一键生成 MSI 安装包。

.DESCRIPTION
  流程：
    1. 用 dotnet publish 发布应用；
    2. 用 heat.exe 递归收集发布目录下的所有文件；
    3. 生成 product.wxs，再用 candle.exe + light.exe 编译链接出 .msi；
    4. 若本机没有 WiX Toolset v3，会尝试通过 winget 自动安装（或提示你手动装）；
    5. 卸载时删除程序运行时写入的注册表项（目录背景菜单、.new_file_occupancy 等）。
       按机器安装时清理 HKLM + HKCU，按用户安装（-PerUser）时没有管理员权限，只清理 HKCU。

  前置条件：
    a) 已安装 .NET SDK；
    b) WiX Toolset v3 —— 脚本会自动用 winget 安装，也可手动：
       winget install --id WiXToolset.WiXToolset -e
    c) 默认是「框架依赖」模式，目标电脑需装 .NET Desktop Runtime 10；
       想免运行时用 -SelfContained（体积会大很多）。

.EXAMPLE
  powershell -NoProfile -ExecutionPolicy Bypass -File .\build-msi.ps1
  默认：Release / win-x64 / 框架依赖 / 按机器安装，输出到 .\dist

.EXAMPLE
  .\build-msi.ps1 -SelfContained
  自包含版本（目标机无需 .NET 运行时）。

.EXAMPLE
  .\build-msi.ps1 -Version 2.0.0 -PerUser
  指定版本号，按用户安装（无需管理员）。
#>

[CmdletBinding()]
param(
    [string]$Configuration = 'Release',
    [string]$Runtime       = 'win-x64',      # win-x64 / win-x86 / win-arm64
    [switch]$SelfContained,                  # 自包含（目标机无需 .NET 运行时）
    [string]$Version       = '',             # 留空则自动从 csproj 的 FileVersion 读取
    [string]$ProductName   = 'NewFile++',
    [string]$Manufacturer  = 'NewFile++',
    [string]$UpgradeCode   = '{A5F1C4E2-7B3D-4E6A-9C8B-2D5F0E1A7C3B}',  # 升级标识，各版本间请保持一致
    [string]$Language      = '2052',         # 2052 = 简体中文，1033 = 英语
    [switch]$PerUser,                        # 默认按机器安装；开启后按用户安装
    [string]$OutputDir     = '',             # 留空则输出到 <脚本目录>\dist
    [switch]$InstallTools                    # 缺工具时自动安装、不询问
)

Set-StrictMode -Version 2.0
$ErrorActionPreference = 'Stop'

Set-Location ..

# --------------------------
# Funcution
# --------------------------

function Write-Step { param([string]$Msg) Write-Host "`n==> $Msg" -ForegroundColor Cyan }
function Write-Ok   { param([string]$Msg) Write-Host "    $Msg" -ForegroundColor Green }
function Write-Warn { param([string]$Msg) Write-Host "    $Msg" -ForegroundColor Yellow }

function Xml-Escape {
    param([string]$S)
    if ($null -eq $S) { return '' }
    return [System.Security.SecurityElement]::Escape($S)
}

function ConvertTo-Rtf {
    # 把纯文本粗略转成 RTF（非 ASCII 字符用 \uN? 转义），供安装界面“许可协议”页使用
    param([string]$Text)
    $sb = New-Object System.Text.StringBuilder
    [void]$sb.Append('{\rtf1\ansi\deff0{\fonttbl{\f0\fnil\fcharset0 Segoe UI;}}\viewkind4\uc1\pard\f0\fs20 ')
    foreach ($ch in $Text.ToCharArray()) {
        $code = [int]$ch
        switch ($code) {
            92  { [void]$sb.Append('\\') }        # backslash
            123 { [void]$sb.Append('\{') }        # {
            125 { [void]$sb.Append('\}') }        # }
            10  { [void]$sb.Append('\par ') }     # LF
            13  { }                               # CR 忽略
            default {
                if ($code -lt 128) { [void]$sb.Append($ch) }
                else               { [void]$sb.Append('\u' + $code + '?') }
            }
        }
    }
    [void]$sb.Append('}')
    return $sb.ToString()
}

# WiX 定位函数
# -------------------------- 
function Resolve-Wix {
    $candle = (Get-Command candle.exe -ErrorAction SilentlyContinue).Source
    if ($candle) {
        $dir = Split-Path -Parent $candle
        return [pscustomobject]@{ Candle = $candle; Light = (Join-Path $dir 'light.exe'); Heat = (Join-Path $dir 'heat.exe') }
    }
    $pf = @($env:ProgramFiles)
    if (${env:ProgramFiles(x86)}) { $pf += ${env:ProgramFiles(x86)} }
    $candidateDirs = @()
    foreach ($p in $pf) {
        $candidateDirs += @(Get-ChildItem -Path $p -Directory -Filter 'WiX Toolset v3.*' -ErrorAction SilentlyContinue)
    }
    foreach ($d in $candidateDirs) {
        $c = Join-Path $d.FullName 'bin\candle.exe'
        if (Test-Path $c) {
            return [pscustomobject]@{ Candle = $c; Light = (Join-Path $d.FullName 'bin\light.exe'); Heat = (Join-Path $d.FullName 'bin\heat.exe') }
        }
    }
    return $null
}

function Install-Wix {
    Write-Warn '正在通过 winget 安装 WiX Toolset v3（需要管理员权限与联网，可能弹 UAC）...'
    winget install --id WiXToolset.WiXToolset -e --silent --accept-package-agreements --accept-source-agreements
    if ($LASTEXITCODE -ne 0) {
        throw "WiX 安装失败（winget 退出码 $LASTEXITCODE）。请在管理员 PowerShell 里手动执行：winget install --id WiXToolset.WiXToolset -e"
    }
}

# --------------------------
# 读取配置项
# --------------------------

# 初始化
# 首先尝试导入 YML
try {
    Import-Module powershell-yaml
} catch {
    Install-Module -Name powershell-yaml -Scope CurrentUser -Force
    Import-Module powershell-yaml
}

$yamlConfig = Get-Content -Path ".\install\config.yaml" -Raw -Encoding UTF8 | ConvertFrom-Yaml

# WiX 数据
$shortcutRegRoot = 'HKCU'
$Description     = "$ProductName Setup"
$ExeName         = $yamlConfig.ExeName
$ShortcutGuid    = $yamlConfig.ShortcutGuid
$CleanupGuid     = $yamlConfig.CleanupGuid                             # 卸载注册表清理组件的 Guid
$AppName         = $yamlConfig.AppName                                 # 程序写注册表时使用的固定名称（见 configWindow.cs 的 dirBackKeyPath）

$productXml = Get-Content -Path ".\install\product-template.wxs" -Raw -Encoding UTF8


# ---------------- 基础检查与路径 ----------------
$ProjectRoot = Join-Path $PSScriptRoot ".."
$csproj      = Join-Path $ProjectRoot $yamlConfig.csprojFileName
$iconSrc     = Join-Path $ProjectRoot $yamlConfig.iconStrFileName
$licenseSrc  = Join-Path $ProjectRoot $yamlConfig.licenseStrFileName

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '未找到 dotnet，请先安装 .NET SDK：https://dotnet.microsoft.com/download'
}
if (-not (Test-Path $csproj)) { throw "找不到项目文件：$csproj" }

# ---------------- 版本号 ----------------
if ([string]::IsNullOrWhiteSpace($Version)) {
    $raw = Get-Content -Raw $csproj
    $m   = [regex]::Match($raw, '<FileVersion>(?<v>[^<]+)</FileVersion>')
    $fv  = if ($m.Success) { $m.Groups['v'].Value } else { '1.0.0' }
    $parts = $fv.Split('.')
    $keep  = if ($parts.Count -ge 3) { 3 } else { $parts.Count }
    $Version = ($parts[0..($keep - 1)] -join '.')
    Write-Ok "自动读取版本号：FileVersion=$fv  ->  MSI 版本=$Version"
}
if ($Version -notmatch '^\d+\.\d+\.\d+(\.\d+)?$') {
    throw "版本号格式不正确（应为 x.y.z 或 x.y.z.w）：$Version"
}

if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Join-Path $ProjectRoot 'dist'
}

# ---------------- 定位 / 安装 WiX Toolset v3 ----------------


$wix = Resolve-Wix
if (-not $wix) {
    if ($InstallTools) {
        Install-Wix
    }
    else {
        $ans = Read-Host '未检测到 WiX Toolset v3，是否现在自动安装？[Y/n]'
        if ($ans -eq '' -or $ans -match '^[Yy]') { Install-Wix }
        else { throw '缺少 WiX Toolset v3。请手动安装：winget install --id WiXToolset.WiXToolset -e' }
    }
    $wix = Resolve-Wix
    if (-not $wix) { throw '安装后仍未找到 WiX 工具（candle/light/heat），请重新打开终端后再试。' }
}
Write-Ok "WiX 工具目录：$(Split-Path -Parent $wix.Candle)"

# ---------------- 构建目录（放到无空格/无中文的临时路径，规避 WiX 路径问题）----------------
$buildRoot  = Join-Path $env:TEMP 'newfilepp_msi_build'
if (Test-Path $buildRoot) { Remove-Item $buildRoot -Recurse -Force }
$publishDir = Join-Path $buildRoot 'publish'
$stageDir   = Join-Path $buildRoot 'stage'
$objDir     = Join-Path $buildRoot 'obj'
New-Item -ItemType Directory -Force -Path $publishDir, $stageDir, $objDir | Out-Null

# ---------------- 1) dotnet publish ----------------
Write-Step "1/4 发布应用（$Configuration / $Runtime / self-contained=$($SelfContained.IsPresent)）"
$selfContainedVal = if ($SelfContained) { 'true' } else { 'false' }
$pubArgs = @('publish', $csproj, '-c', $Configuration, '-r', $Runtime, '-o', $publishDir, '--self-contained', $selfContainedVal)
& dotnet @pubArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet publish 失败（退出码 $LASTEXITCODE）。" }
Get-ChildItem -Path $publishDir -Recurse -Filter *.pdb -ErrorAction SilentlyContinue | Remove-Item -Force
Write-Ok "发布完成：$publishDir"

# ---------------- 2) 图标与许可证 ----------------
$iconStaging = Join-Path $stageDir 'app.ico'
if (Test-Path $iconSrc) { Copy-Item $iconSrc $iconStaging } else { Write-Warn '未找到 icon\exe.ico，MSI 将不带“添加/删除程序”图标。' }

$licenseRtf = Join-Path $stageDir 'license.rtf'
$licenseText = ''
if (Test-Path $licenseSrc) {
    $licenseText = [System.IO.File]::ReadAllText($licenseSrc)
}
else {
    $licenseText = "This software is provided 'as is', without warranty of any kind.`r`nSee the LICENSE file for details."
}
Set-Content -Path $licenseRtf -Value (ConvertTo-Rtf $licenseText) -Encoding ASCII

# ---------------- 3) 生成并编译 WiX 源 ----------------
Write-Step '2/4 生成 WiX 源文件（heat 收集文件 + 手写 product.wxs）'

$componentsWxs = Join-Path $stageDir 'components.wxs'
$productWxs    = Join-Path $stageDir 'product.wxs'

# heat 递归收集发布目录下所有文件；-var var.publishDir 让 Source 变成变量，稍后由 candle 的 -d 解析成绝对路径
& $wix.Heat dir $publishDir -cg ProductComponents -dr INSTALLDIR -gg -srd -var var.publishDir -out $componentsWxs
if ($LASTEXITCODE -ne 0) { throw 'heat 收集文件失败。' }

# 决定安装位置 / 架构
if ($PerUser) {
    $programFilesDirId = 'LocalAppDataFolder'
    $installScope      = 'perUser'
}
else {
    $programFilesDirId = if ($Runtime -match 'x64|arm64') { 'ProgramFiles64Folder' } else { 'ProgramFilesFolder' }
    $installScope      = 'perMachine'
}
$arch = switch -Regex ($Runtime) {
    'x64'   { 'x64' }
    'x86'   { 'x86' }
    'arm64' { 'arm64' }
    default { 'x64' }
}

# ---------------- 卸载时要清理的注册表项（程序运行时写入、MSI 未跟踪）----------------
# 这些键由程序运行时创建（Registry.ClassesRoot 会落到 HKLM / HKCU 的 Software\Classes），
# MSI 里没有对应组件，必须显式声明才能随卸载删除。
$runtimeRegKeys = @(
    'Software\Classes\.new_file_occupancy'
    "Software\Classes\directory\background\shell\$AppName"
    'Software\Classes\xyz.admincmd.NewFile.occupancy'
    'Software\xyz.admincmd.newfile'    # 程序写在 HKCU；HKLM 下若有同名残留一并清掉
)

# HKCU 任何安装范围都能删；HKLM 需要管理员权限，只在按机器安装时声明，避免按用户安装时卸载失败
$cleanupHives = @('HKCU')
if (-not $PerUser) { $cleanupHives += 'HKLM' }

# 64 位程序写的是 64 位注册表视图，清理组件必须落在同一视图，否则只会删到 Wow6432Node
$win64 = if ($arch -in @('x64', 'arm64')) { 'yes' } else { 'no' }

$cleanupSb    = New-Object System.Text.StringBuilder
$cleanupIndex = 0
foreach ($regKey in $runtimeRegKeys) {
    foreach ($hive in $cleanupHives) {
        $cleanupIndex++
        [void]$cleanupSb.AppendLine("      <RemoveRegistryKey Id=`"RemoveRuntimeReg_${hive}_$cleanupIndex`" Root=`"$hive`" Key=`"$regKey`" Action=`"removeOnUninstall`" />")
    }
}
$runtimeRegCleanupXml = $cleanupSb.ToString().TrimEnd()

Write-Ok "卸载清理注册表：$($cleanupHives -join ' + ') × $($runtimeRegKeys.Count) 项（Win64=$win64）"

$productXml = $productXml.
    Replace('__PRODUCT_NAME__',     (Xml-Escape $ProductName)).
    Replace('__MANUFACTURER__',     (Xml-Escape $Manufacturer)).
    Replace('__VERSION__',          (Xml-Escape $Version)).
    Replace('__LANGUAGE__',         (Xml-Escape $Language)).
    Replace('__UPGRADE_CODE__',     (Xml-Escape $UpgradeCode)).
    Replace('__INSTALL_SCOPE__',    (Xml-Escape $installScope)).
    Replace('__PLATFORM__',         (Xml-Escape $arch)).
    Replace('__DESCRIPTION__',      (Xml-Escape $Description)).
    Replace('__ICON_PATH__',        (Xml-Escape $iconStaging)).
    Replace('__LICENSE_RTF__',      (Xml-Escape $licenseRtf)).
    Replace('__PROGRAM_FILES_DIR__',(Xml-Escape $programFilesDirId)).
    Replace('__INSTALLDIR_NAME__',  (Xml-Escape $ProductName)).
    Replace('__EXE_NAME__',         (Xml-Escape $ExeName)).
    Replace('__REG_ROOT__',         (Xml-Escape $shortcutRegRoot)).
    Replace('__SHORTCUT_GUID__',    (Xml-Escape $ShortcutGuid)).
    Replace('__APP_NAME__',         (Xml-Escape $AppName)).
    Replace('__CLEANUP_GUID__',     (Xml-Escape $CleanupGuid)).
    Replace('__WIN64__',            (Xml-Escape $win64)).
    Replace('__RUNTIME_REG_CLEANUP__', $runtimeRegCleanupXml)


Set-Content -Path $productWxs -Value $productXml -Encoding UTF8

# ---------------- 4) candle + light ----------------
Write-Step "3/4 编译并链接 MSI（candle + light，架构：$arch）"

& $wix.Candle $productWxs $componentsWxs -ext WixUIExtension -arch $arch "-dpublishDir=$publishDir" -o "$objDir\"
if ($LASTEXITCODE -ne 0) { throw 'candle 编译失败。' }

$productObj    = Join-Path $objDir 'product.wixobj'
$componentsObj  = Join-Path $objDir 'components.wixobj'
$msiTemp       = Join-Path $buildRoot "$($ProductName).msi"

& $wix.Light $productObj $componentsObj -ext WixUIExtension -out $msiTemp
if ($LASTEXITCODE -ne 0) { throw 'light 链接失败。' }

# ---------------- 输出 ----------------
Write-Step '4/4 输出 MSI'
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null
$msiName = "${ProductName}_${Version}_${Runtime}.msi"
$msiOut  = Join-Path $OutputDir $msiName
Copy-Item $msiTemp $msiOut -Force

$sizeMB = [math]::Round((Get-Item $msiOut).Length / 1MB, 2)
Write-Host ''
Write-Host "已生成：$msiOut" -ForegroundColor Green
Write-Host "大小：$sizeMB MB"
Write-Host ''
Write-Host "安装：  msiexec /i `"$msiOut`"" -ForegroundColor Yellow
Write-Host "卸载：  msiexec /x `"$msiOut`"" -ForegroundColor Yellow
