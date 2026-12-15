<#
.SYNOPSIS
    Builds Release binaries, creates Brgy_Maly_System_v1.0_Portable.zip,
    and compiles Brgy_Maly_System_Setup_v1.0.exe using Inno Setup 6.
#>
$ErrorActionPreference = "Stop"

$RepoRoot = Split-Path -Parent $PSScriptRoot
$SlnPath = Join-Path $RepoRoot "Brgy_Maly_System.sln"
$ReleaseBin = Join-Path $RepoRoot "Brgy_Maly_System\bin\Release"
$TemplatesDir = Join-Path $RepoRoot "Brgy_Maly_System\Templates"
$OutDir = Join-Path $RepoRoot "ReleaseOutput"
$StagingRoot = Join-Path $OutDir "_staging"
$StagingApp = Join-Path $StagingRoot "BrgyMalySystem"
$ZipPath = Join-Path $OutDir "Brgy_Maly_System_v1.0_Portable.zip"
$IssPath = Join-Path $PSScriptRoot "BrgyMalySystem.iss"
$SetupExePath = Join-Path $OutDir "Brgy_Maly_System_Setup_v1.0.exe"

Write-Host "=== 1. Locating MSBuild ==="
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$msbuild = $null
if (Test-Path $vswhere) {
    $msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
}
if (-not $msbuild -or -not (Test-Path $msbuild)) {
    $fallbackMsbuild = "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
    if (Test-Path $fallbackMsbuild) { $msbuild = $fallbackMsbuild }
}
if (-not $msbuild) {
    throw "MSBuild.exe not found. Please ensure Visual Studio or MSBuild Tools is installed."
}
Write-Host "Using MSBuild: $msbuild"

Write-Host "=== 2. Building Release Configuration ==="
& $msbuild $SlnPath /t:Build /p:Configuration=Release /v:minimal
if ($LASTEXITCODE -ne 0) {
    throw "MSBuild Release build failed with exit code $LASTEXITCODE."
}

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

Write-Host "=== 3. Staging Portable Release Package ==="
if (Test-Path $StagingRoot) {
    Remove-Item -Recurse -Force $StagingRoot
}
New-Item -ItemType Directory -Force -Path $StagingApp | Out-Null

Get-ChildItem -Path $ReleaseBin -File | Where-Object {
    $_.Extension -ne ".pdb" -and
    $_.Extension -ne ".xml" -and
    $_.Name -ne "dbconfig.dat" -and
    $_.Name -notlike "*.vshost.*"
} | Copy-Item -Destination $StagingApp -Force

$StagingTemplates = Join-Path $StagingApp "Templates"
New-Item -ItemType Directory -Force -Path $StagingTemplates | Out-Null
$OfficialTemplates = @(
    "HouseholdImportTemplate.xlsx",
    "HouseholdImportTemplate.csv",
    "ResidentImportTemplate.xlsx",
    "ResidentImportTemplate.csv"
)
foreach ($tpl in $OfficialTemplates) {
    $srcTpl = Join-Path $TemplatesDir $tpl
    if (Test-Path $srcTpl) {
        Copy-Item -Path $srcTpl -Destination $StagingTemplates -Force
    }
}

Write-Host "=== 4. Creating Portable Zip ==="
if (Test-Path $ZipPath) { Remove-Item -Force $ZipPath }
Compress-Archive -Path $StagingApp -DestinationPath $ZipPath -CompressionLevel Optimal -Force
Remove-Item -Recurse -Force $StagingRoot

Write-Host "=== 5. Compiling Inno Setup Installer ==="
$isccCandidates = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 6\ISCC.exe",
    (Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 6\ISCC.exe")
)
$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    $cmdIscc = Get-Command iscc -ErrorAction SilentlyContinue
    if ($cmdIscc) { $iscc = $cmdIscc.Source }
}

if ($iscc) {
    Write-Host "Using ISCC: $iscc"
    & $iscc $IssPath
    if ($LASTEXITCODE -ne 0) {
        throw "ISCC.exe failed with exit code $LASTEXITCODE."
    }
} else {
    Write-Warning "Inno Setup 6 (ISCC.exe) was not found. Portable ZIP created, but Setup.exe was skipped."
}

Write-Host ""
Write-Host "=== Build Outputs ==="
if (Test-Path $ZipPath) {
    $z = Get-Item $ZipPath
    Write-Host ("Portable ZIP : {0} ({1:N0} bytes)" -f $z.FullName, $z.Length)
}
if (Test-Path $SetupExePath) {
    $e = Get-Item $SetupExePath
    Write-Host ("Setup EXE    : {0} ({1:N0} bytes)" -f $e.FullName, $e.Length)
}
