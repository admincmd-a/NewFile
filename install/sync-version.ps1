# 1. 解析 .csproj 获取版本号（优先取 FileVersion，其次取 Version）
$csprojPath = "..\NewFile++.csproj"
$nsiPath = "setup_merged.nsi"

if (-not (Test-Path $csprojPath)) { Write-Error "找不到 .csproj 文件"; exit 1 }
if (-not (Test-Path $nsiPath)) { Write-Error "找不到 .nsi 文件"; exit 1 }

[xml]$csproj = Get-Content $csprojPath
$version = $csproj.Project.PropertyGroup.FileVersion
if (-not $version) { $version = $csproj.Project.PropertyGroup.Version }
$version = $version | Select-Object -First 1

# 2. 确保版本号是 4 段（补 .0）
if ($version -match '^\d+\.\d+\.\d+$') {
    $version = "$version.0"
} elseif ($version -notmatch '^\d+\.\d+\.\d+\.\d+$') {
    Write-Error "版本号格式不合法（需要 x.x.x 或 x.x.x.x），当前获取到的是: $version"
    exit 1
}

# 3. 正则替换 NSIS 文件
$nsiContent = Get-Content $nsiPath -Raw
# 匹配 !define APP_VERSION   "1.0.5.21"（允许中间有任意数量的空格）
$pattern = '(!define APP_VERSION\s+)"[^"]+"'
$replacement = '${1}"' + $version + '"'

if ($nsiContent -match $pattern) {
    $nsiContent = $nsiContent -replace $pattern, $replacement
    # 必须使用 -NoNewline 和 UTF8 保存，防止把 NSIS 文件的换行符搞坏
    Set-Content -Path $nsiPath -Value $nsiContent -NoNewline -Encoding UTF8
    Write-Host "✅ 成功将 setup_merged.nsi 中的 APP_VERSION 更新为: $version" -ForegroundColor Green
} else {
    Write-Warning "⚠️ 在 setup_merged.nsi 中没有找到 !define APP_VERSION 定义，跳过替换。"
}