@echo off
REM ============================================================
REM  Build native bootstrap NekoparaRu (version.dll) - TWO EDITIONS
REM ============================================================
REM  Usage:
REM     build_bootstrap.bat              -> build both editions
REM     build_bootstrap.bat player       -> PLAYER edition (no text collection)
REM     build_bootstrap.bat extractor    -> EXTRACTOR edition (collects untranslated text)
REM
REM  Output:
REM     Build\Player\version.dll     -> for players, put into the game
REM     Build\Extractor\version.dll  -> for translators, collects NekoparaRu\Untranslated.txt
REM ============================================================
setlocal

set ROOT=%~dp0
set SRC=%ROOT%Source\NativeBootstrap\version_proxy.cpp
set DEF=%ROOT%Source\NativeBootstrap\version.def
set VCVARS=C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\VC\Auxiliary\Build\vcvars64.bat

set EDITION=%~1
if "%EDITION%"=="" set EDITION=all

call "%VCVARS%" >nul 2>&1
if errorlevel 1 (
    echo [X] Failed to init MSVC environment.
    exit /b 1
)

if /I "%EDITION%"=="all"     goto build_all
if /I "%EDITION%"=="player"  goto build_player
if /I "%EDITION%"=="extractor" goto build_extractor
echo [X] Unknown edition "%EDITION%". Use: player ^| extractor ^| all
exit /b 1

:build_all
call :build Player 0
if errorlevel 1 exit /b 1
call :build Extractor 1
if errorlevel 1 exit /b 1
goto done

:build_player
call :build Player 0
goto done

:build_extractor
call :build Extractor 1
goto done

:build
REM %1 = folder name, %2 = NKR_COLLECT_TEXT (1 = collect, 0 = off)
set OUT=%ROOT%Build\%1
if not exist "%OUT%" mkdir "%OUT%"
cd /d "%OUT%"
echo [*] Compiling version.dll [%1] (NKR_COLLECT_TEXT=%2)...
cl.exe /nologo /O2 /MT /EHsc /LD /utf-8 /DUNICODE /D_UNICODE /DNKR_COLLECT_TEXT=%2 "%SRC%" /Fe:version.dll /link /DEF:"%DEF%" /SUBSYSTEM:WINDOWS
if errorlevel 1 (
    echo [X] Compile failed.
    exit /b 1
)
echo [OK] Done: %OUT%\version.dll
dir version.dll
exit /b 0

:done
echo.
echo [OK] All editions built. See %ROOT%Build\Player and %ROOT%Build\Extractor
endlocal
