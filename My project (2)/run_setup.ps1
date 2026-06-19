﻿# EnglishWords - PowerShell Setup
param([switch]$SkipUnity)

$unityPath = "F:\Unity\2022.3.62f3c1\Editor\Unity.exe"
$projectDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$logFile = Join-Path $projectDir "Logs\setup_powershell.log"

Write-Host "============================================" -ForegroundColor Cyan
Write-Host "  EnglishWords - PowerShell Setup" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""

if (-not (Test-Path $unityPath)) {
    Write-Host "ERROR: Unity not found at $unityPath" -ForegroundColor Red
    Write-Host "Open the project manually and run: Tools > EnglishWords > Full Setup (One Click)"
    exit 1
}
Write-Host "Unity: $unityPath" -ForegroundColor Green
Write-Host "Project: $projectDir" -ForegroundColor Green
Write-Host ""

if (-not $SkipUnity) {
    $steps = @(
        @{ N="Generate Scenes"; M="EnglishWords.Editor.FullSetup.Step2_GenerateAllScenes" },
        @{ N="Configure Build Settings"; M="EnglishWords.Editor.FullSetup.Step3_ConfigureBuildSettings" },
        @{ N="Wire Up References"; M="EnglishWords.Editor.FullSetup.Step4_WireUpReferences" }
    )
    $i = 1
    foreach ($s in $steps) {
        Write-Host "[$i/3] $($s.N)..." -ForegroundColor Yellow
        $proc = Start-Process -FilePath $unityPath -ArgumentList @(
            "-projectPath", $projectDir, "-quit", "-batchmode", "-nographics",
            "-logFile", $logFile, "-executeMethod", $s.M
        ) -Wait -PassThru -NoNewWindow
        if ($proc.ExitCode -ne 0) {
            Write-Host "  WARNING: exit code $($proc.ExitCode)" -ForegroundColor Red
        } else {
            Write-Host "  Done." -ForegroundColor Green
        }
        $i++
    }
}

Write-Host ""
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "  Open the project in Unity and press Play." -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
