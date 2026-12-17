$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

Get-Process -Name 'ThinkTX16TControl' -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 250

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    throw "未找到 Windows 内置 C# 编译器: $csc"
}

# 1. Generate clean multi-resolution app.ico so the EXE looks polished in Explorer
Add-Type -AssemblyName System.Drawing
$iconPath = Join-Path $PSScriptRoot 'src\app.ico'

$bmp = New-Object System.Drawing.Bitmap(64, 64)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.Clear([System.Drawing.Color]::Transparent)

$bgBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 37, 99, 235))
$borderPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 255, 255, 255), 3.5)
$g.FillRectangle($bgBrush, 6, 10, 52, 36)
$g.DrawRectangle($borderPen, 6, 10, 52, 36)

$standPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 148, 163, 184), 4.0)
$g.DrawLine($standPen, 16, 54, 48, 54)

$redBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(255, 244, 63, 94))
$g.FillEllipse($redBrush, 39, 17, 12, 12)

$barPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(255, 240, 242, 245), 3.5)
$g.DrawLine($barPen, 14, 36, 33, 36)
$g.Dispose()

# Encode PNG-compressed ICO (Vista+ native 64x64 crisp icon)
$pngMs = New-Object System.IO.MemoryStream
$bmp.Save($pngMs, [System.Drawing.Imaging.ImageFormat]::Png)
$pngBytes = $pngMs.ToArray()
$pngMs.Dispose()
$bmp.Dispose()

$icoFs = [System.IO.File]::Create($iconPath)
$bw = New-Object System.IO.BinaryWriter($icoFs)
$bw.Write([uint16]0)          # Reserved
$bw.Write([uint16]1)          # Type 1 = ICO
$bw.Write([uint16]1)          # Count = 1
$bw.Write([byte]64)           # Width
$bw.Write([byte]64)           # Height
$bw.Write([byte]0)            # Palette
$bw.Write([byte]0)            # Reserved
$bw.Write([uint16]1)          # Color planes
$bw.Write([uint16]32)         # Bits per pixel
$bw.Write([uint32]$pngBytes.Length)
$bw.Write([uint32]22)         # Offset (6 + 16)
$bw.Write($pngBytes)
$bw.Flush()
$bw.Close()

# 2. Compile single-file native Windows executable with embedded Web UI
$wpfDir = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF'
$outExe = Join-Path $PSScriptRoot 'ThinkTX16TControl.exe'

& $csc /nologo /optimize+ /codepage:65001 /target:winexe `
    "/out:$outExe" `
    "/win32icon:$iconPath" `
    "/resource:web\index.html,ThinkTX16T.WebUI.html" `
    "/reference:$wpfDir\PresentationFramework.dll" `
    "/reference:$wpfDir\PresentationCore.dll" `
    "/reference:$wpfDir\WindowsBase.dll" `
    "/reference:System.Xaml.dll" `
    "/reference:System.Windows.Forms.dll" `
    "/reference:System.Drawing.dll" `
    "/reference:System.Web.Extensions.dll" `
    src\AppConfig.cs `
    src\HardwareController.cs `
    src\TrayAndFlyoutUI.cs `
    src\WebServer.cs `
    src\Program.cs

if ($LASTEXITCODE -ne 0) {
    throw "编译失败，退出码: $LASTEXITCODE"
}

Write-Host "Build succeeded: $outExe ($((Get-Item $outExe).Length) bytes)"
