@echo off
setlocal enabledelayedexpansion

echo ============================================
echo   EnglishWords - Auto Setup Launcher
echo ============================================
echo.

set UNITY_EXE=F:\Unity\2022.3.62f3c1\Editor\Unity.exe
set PROJECT_DIR=%~dp0
set LOG_FILE=%PROJECT_DIR%Logs\setup_batch.log

if not exist "%UNITY_EXE%" (
    echo ERROR: Unity not found at %UNITY_EXE%
    pause
    exit /b 1
)
echo Unity: %UNITY_EXE%
echo Project: %PROJECT_DIR%

REM Step 2: Generate Scenes
echo [1/4] Generating scenes...
"%UNITY_EXE%" -projectPath "%PROJECT_DIR%" -quit -batchmode -nographics -logFile "%LOG_FILE%" -executeMethod "EnglishWords.Editor.FullSetup.Step2_GenerateAllScenes"
if %ERRORLEVEL% NEQ 0 echo WARNING: batch returned code %ERRORLEVEL%

REM Step 3: Configure Build Settings
echo [2/4] Configuring Build Settings...
"%UNITY_EXE%" -projectPath "%PROJECT_DIR%" -quit -batchmode -nographics -logFile "%LOG_FILE%" -executeMethod "EnglishWords.Editor.FullSetup.Step3_ConfigureBuildSettings"

REM Step 4: Wire Up References
echo [3/4] Wiring up GameData references...
"%UNITY_EXE%" -projectPath "%PROJECT_DIR%" -quit -batchmode -nographics -logFile "%LOG_FILE%" -executeMethod "EnglishWords.Editor.FullSetup.Step4_WireUpReferences"

REM Step 5: Open Main Scene
echo [4/4] Opening main scene...
start "" "%UNITY_EXE%" -projectPath "%PROJECT_DIR%" -executeMethod "EnglishWords.Editor.FullSetup.Step5_OpenMainScene"

echo.
echo ============================================
echo   Setup scripts executed.
echo   Open the project in Unity and press Play.
echo ============================================
pause
