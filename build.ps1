# 上班鼓励器 · 一键构建
# 无需安装任何 SDK / 运行库，直接调用 Windows 自带的 C# 编译器
# 用法：在 PowerShell 中执行  .\build.ps1
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$src  = Join-Path $root "src"
$out  = Join-Path $root "上班鼓励器.exe"
$icon = Join-Path $root "app.ico"

$csc = @(
    "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe",
    "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1

if (-not $csc) {
    throw "未找到系统自带的 C# 编译器（.NET Framework 4.x）。Win10/11 通常在 设置 → 应用 → 可选功能 → .NET Framework 4.8 高级服务 中启用。"
}

$files = @(Get-ChildItem -Path $src -Filter *.cs | ForEach-Object { $_.FullName })
if ($files.Count -eq 0) { throw "未找到源码：$src" }

$cscArgs = New-Object System.Collections.ArrayList
[void]$cscArgs.Add("/nologo")
[void]$cscArgs.Add("/target:winexe")
[void]$cscArgs.Add("/optimize+")
[void]$cscArgs.Add("/out:$out")
[void]$cscArgs.Add("/reference:System.dll")
[void]$cscArgs.Add("/reference:System.Core.dll")
[void]$cscArgs.Add("/reference:System.Windows.Forms.dll")
[void]$cscArgs.Add("/reference:System.Drawing.dll")
[void]$cscArgs.Add("/reference:System.Web.Extensions.dll")
if (Test-Path $icon) { [void]$cscArgs.Add("/win32icon:$icon") }
foreach ($f in $files) { [void]$cscArgs.Add($f) }

Write-Host "编译器：$csc"
Write-Host "源码数：$($files.Count) 个 .cs"
Write-Host "正在编译 -> $out"

& $csc $cscArgs.ToArray()
if ($LASTEXITCODE -ne 0) { throw "编译失败，退出码 $LASTEXITCODE" }

$size = [math]::Round((Get-Item $out).Length / 1KB, 1)
Write-Host "构建完成：$out（$size KB，双击即可运行，免安装）" -ForegroundColor Green
