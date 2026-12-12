[CmdletBinding()]
param(
    [switch]$Clean,
    [switch]$SkipTests
)

$ErrorActionPreference = 'Stop'
$Root = Split-Path -Parent $PSScriptRoot
$Project = Join-Path $Root 'src\MikroIDE\MikroIDE.csproj'
$SmokeTests = Join-Path $Root 'tests\MikroIDE.SmokeTests.csproj'
$Artifacts = Join-Path $Root 'artifacts'
$LogDir = Join-Path $Artifacts 'logs'
$Timestamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$LogFile = Join-Path $LogDir "build-$Timestamp.log"

if ($Clean -and (Test-Path $Artifacts)) {
    Remove-Item $Artifacts -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $LogDir | Out-Null
Start-Transcript -Path $LogFile -Force | Out-Null

function Invoke-DotNet {
    param([Parameter(Mandatory)][string[]]$Arguments)
    Write-Host ("`n> dotnet " + ($Arguments -join ' ')) -ForegroundColor Cyan
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet command failed with exit code ${LASTEXITCODE}: dotnet $($Arguments -join ' ')"
    }
}

try {
    Set-Location $Root
    Write-Host '===============================================' -ForegroundColor DarkCyan
    Write-Host ' MikroIDE - Windows x64 Release Builder' -ForegroundColor Cyan
    Write-Host '===============================================' -ForegroundColor DarkCyan

    if (-not $IsWindows -and $env:OS -ne 'Windows_NT') {
        throw 'This project is WPF and must be built on Windows 10/11 x64.'
    }
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        throw '.NET SDK was not found. Install the .NET 10 SDK and run this script again.'
    }
    $sdkList = & dotnet --list-sdks
    $sdkList | ForEach-Object { Write-Host $_ }
    if (-not ($sdkList -match '(^|\s)10\.')) {
        throw '.NET 10 SDK is required. Install the .NET 10 SDK (Visual Studio is not required).'
    }
    if (-not (Test-Path $Project)) { throw "Project file not found: $Project" }

    Write-Host "`n[1/8] Restore application packages" -ForegroundColor Yellow
    Invoke-DotNet -Arguments @('restore', $Project)

    Write-Host "`n[2/8] Build Release x64" -ForegroundColor Yellow
    Invoke-DotNet -Arguments @('build', $Project, '-c', 'Release', '--no-restore', '-p:PlatformTarget=x64', '-p:UseAppHost=true')

    if (-not $SkipTests) {
        Write-Host "`n[3/8] Restore and run project smoke tests" -ForegroundColor Yellow
        Invoke-DotNet -Arguments @('restore', $SmokeTests)
        Invoke-DotNet -Arguments @('run', '--project', $SmokeTests, '-c', 'Release', '--no-restore')
    } else {
        Write-Warning 'Smoke tests were skipped by request.'
    }

    $Fdd = Join-Path $Artifacts 'framework-dependent'
    $Scd = Join-Path $Artifacts 'self-contained'
    $Portable = Join-Path $Artifacts 'portable'
    $InstallerOut = Join-Path $Artifacts 'installer'

    # Clear publish destinations so files from an older build cannot leak into new packages.
    foreach ($directory in @($Fdd, $Scd, $InstallerOut)) {
        if (Test-Path $directory) { Remove-Item $directory -Recurse -Force }
    }
    New-Item -ItemType Directory -Force -Path $Fdd, $Scd, $Portable, $InstallerOut | Out-Null

    Write-Host "`n[4/8] Publish framework-dependent x64" -ForegroundColor Yellow
    Invoke-DotNet -Arguments @('publish', $Project, '-c', 'Release', '-r', 'win-x64', '--self-contained', 'false', '-p:PlatformTarget=x64', '-p:UseAppHost=true', '-o', $Fdd)

    Write-Host "`n[5/8] Publish self-contained x64" -ForegroundColor Yellow
    Invoke-DotNet -Arguments @('publish', $Project, '-c', 'Release', '-r', 'win-x64', '--self-contained', 'true', '-p:PlatformTarget=x64', '-p:UseAppHost=true', '-o', $Scd)
    if (-not (Test-Path (Join-Path $Fdd 'MikroIDE.exe'))) { throw 'Framework-dependent publish did not produce MikroIDE.exe.' }
    if (-not (Test-Path (Join-Path $Scd 'MikroIDE.exe'))) { throw 'Self-contained publish did not produce MikroIDE.exe.' }

    Write-Host "`n[6/8] Assemble Portable package" -ForegroundColor Yellow
    Copy-Item (Join-Path $Root 'docs\README.fa.md') $Scd -Force
    Copy-Item (Join-Path $Root 'docs\README.en.md') $Scd -Force
    Copy-Item (Join-Path $Root 'examples') (Join-Path $Scd 'examples') -Recurse -Force
    Copy-Item (Join-Path $Root 'licenses\THIRD-PARTY-NOTICES.md') $Scd -Force
    $PortableZip = Join-Path $Portable "MikroIDE-Portable-win-x64-$Timestamp.zip"
    Compress-Archive -Path (Join-Path $Scd '*') -DestinationPath $PortableZip -CompressionLevel Optimal -Force

    $FddZip = Join-Path $Artifacts "MikroIDE-FrameworkDependent-win-x64-$Timestamp.zip"
    Compress-Archive -Path (Join-Path $Fdd '*') -DestinationPath $FddZip -CompressionLevel Optimal -Force

    Write-Host "`n[7/8] Build Installer when Inno Setup is installed" -ForegroundColor Yellow
    $ProgramFilesX86 = [Environment]::GetEnvironmentVariable('ProgramFiles(x86)')
    $IsccCandidates = @()
    if ($ProgramFilesX86) { $IsccCandidates += (Join-Path $ProgramFilesX86 'Inno Setup 6\ISCC.exe') }
    if ($env:ProgramFiles) { $IsccCandidates += (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe') }
    $Iscc = $IsccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
    if (-not $Iscc) {
        $command = Get-Command ISCC.exe -ErrorAction SilentlyContinue
        if ($command) { $Iscc = $command.Source }
    }
    if ($Iscc) {
        & $Iscc (Join-Path $PSScriptRoot 'MikroIDE.iss')
        if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed with exit code $LASTEXITCODE" }
    } else {
        Write-Warning 'Inno Setup 6 was not found. The Installer source file is included, but Setup.exe was not generated.'
    }

    Write-Host "`n[8/8] Write hashes and build report" -ForegroundColor Yellow
    $hashFiles = @($PortableZip, $FddZip) + @(Get-ChildItem $InstallerOut -Filter '*.exe' -File -ErrorAction SilentlyContinue | Select-Object -ExpandProperty FullName)
    $hashLines = foreach ($file in $hashFiles) {
        if (Test-Path $file) {
            $hash = Get-FileHash -Algorithm SHA256 -Path $file
            "$($hash.Hash)  $([IO.Path]::GetFileName($file))"
        }
    }
    $hashLines | Set-Content -Path (Join-Path $Artifacts 'SHA256SUMS.txt') -Encoding UTF8

    $report = @"
MikroIDE Build Report
Date: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss zzz')
Configuration: Release / Windows x64
Target: net10.0-windows
Framework-dependent output: $Fdd
Self-contained output: $Scd
Portable ZIP: $PortableZip
Framework-dependent ZIP: $FddZip
Installer: $(if (Test-Path (Join-Path $InstallerOut 'MikroIDE-Setup.exe')) { 'Generated' } else { 'Not generated - install Inno Setup 6 and rerun' })
Smoke tests: $(if ($SkipTests) { 'Skipped' } else { 'Executed' })
Build log: $LogFile
"@
    $report | Set-Content -Path (Join-Path $Artifacts 'BUILD-REPORT.txt') -Encoding UTF8
    Write-Host $report -ForegroundColor Green
    Write-Host 'Build workflow completed.' -ForegroundColor Green
}
catch {
    Write-Host "`nBUILD FAILED: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Log: $LogFile" -ForegroundColor Yellow
    Stop-Transcript | Out-Null
    exit 1
}
finally {
    try { Stop-Transcript | Out-Null } catch { }
}
