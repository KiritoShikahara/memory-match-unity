@echo off
setlocal
rem ccneo command on PATH (the installer adds this folder to the user's PATH).
set "CCNEO_MJS=%~dp0..\bin\ccneo.mjs"
if not exist "%CCNEO_MJS%" if exist "%USERPROFILE%\.ccneo\settings.cmd" call "%USERPROFILE%\.ccneo\settings.cmd"
if not exist "%CCNEO_MJS%" set "CCNEO_MJS=%CCNEO_HOME%\bin\ccneo.mjs"
if not exist "%CCNEO_MJS%" (echo ccneo not found. Run ccneo-setup.exe again. & pause & exit /b 1)
node "%CCNEO_MJS%" %*
