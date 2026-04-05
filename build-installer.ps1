param(
    [string]$Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$appProject = Join-Path $root "EasyScreenshot\\EasyScreenshot.csproj"
$publishDir = Join-Path $root "artifacts\\publish"
$installerDir = Join-Path $root "artifacts\\installer"
$issPath = Join-Path $root "installer.iss"
$isccPath = "C:\Users\anon\AppData\Local\Programs\Inno Setup 6\ISCC.exe"

if (-not (Test-Path $isccPath)) {
    throw "Inno Setup compiler not found at $isccPath"
}

if (Test-Path $publishDir) { Remove-Item -LiteralPath $publishDir -Recurse -Force }
if (Test-Path $installerDir) { Remove-Item -LiteralPath $installerDir -Recurse -Force }

New-Item -ItemType Directory -Force -Path $publishDir | Out-Null
New-Item -ItemType Directory -Force -Path $installerDir | Out-Null

dotnet publish $appProject -c Release -r $Runtime --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o $publishDir
Get-ChildItem $publishDir -Filter *.pdb -ErrorAction SilentlyContinue | Remove-Item -Force

& $isccPath "/DSourceDir=$publishDir" "/DOutputDir=$installerDir" $issPath

Write-Host ""
Write-Host "Installer built:"
Write-Host (Join-Path $installerDir "EasyScreenshot.Setup.exe")
