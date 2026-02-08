@echo off
setlocal

set CONFIG=%1
if "%CONFIG%"=="" set CONFIG=Debug

rem MSBuild のパスを検索
set MSBUILD=
for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe 2^>nul`) do set MSBUILD=%%i

if "%MSBUILD%"=="" (
    echo エラー: MSBuild が見つかりません。Visual Studio をインストールしてください。
    exit /b 1
)

echo ビルド構成: %CONFIG%
echo MSBuild: %MSBUILD%
echo.

"%MSBUILD%" ClaudeCodeTestApp.sln /p:Configuration=%CONFIG% /p:Platform="Any CPU" /t:Build /v:minimal

if %ERRORLEVEL% neq 0 (
    echo.
    echo ビルド失敗
    exit /b 1
)

echo.
echo ビルド成功: ClaudeCodeTestApp\bin\%CONFIG%\ClaudeCodeTestApp.exe

start "" "ClaudeCodeTestApp\bin\%CONFIG%\ClaudeCodeTestApp.exe"
