param(
    [string]$Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$appProject = Join-Path $root "EasyScreenshot\\EasyScreenshot.csproj"
$setupProject = Join-Path $root "EasyScreenshot.Setup\\EasyScreenshot.Setup.csproj"
$publishDir = Join-Path $root "artifacts\\publish"
$payloadDir = Join-Path $root "EasyScreenshot.Setup\\payload"
$installerDir = Join-Path $root "artifacts\\installer"

if (Test-Path $publishDir) { Remove-Item -LiteralPath $publishDir -Recurse -Force }
if (Test-Path $installerDir) { Remove-Item -LiteralPath $installerDir -Recurse -Force }

New-Item -ItemType Directory -Force -Path $publishDir | Out-Null
New-Item -ItemType Directory -Force -Path $payloadDir | Out-Null
New-Item -ItemType Directory -Force -Path $installerDir | Out-Null

dotnet publish $appProject -c Release -r $Runtime --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o $publishDir
Copy-Item (Join-Path $publishDir "EasyScreenshot.exe") (Join-Path $payloadDir "EasyScreenshot.exe") -Force
dotnet publish $setupProject -c Release -r $Runtime --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o $installerDir
Get-ChildItem $installerDir -Filter *.pdb -ErrorAction SilentlyContinue | Remove-Item -Force

Write-Host ""
Write-Host "Installer built:"
Write-Host (Join-Path $installerDir "EasyScreenshot.Setup.exe")
