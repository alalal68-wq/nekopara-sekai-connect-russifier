# ============================================================
#  Установка русификатора NEKOPARA Sekai Connect
#  Запуск:  powershell -ExecutionPolicy Bypass -File INSTALL.ps1
# ============================================================
param([string]$GamePath = "")

$ErrorActionPreference = 'Stop'
$Host.UI.RawUI.WindowTitle = 'NEKOPARA Ru — установка'

function Step($m) { Write-Host "[*] $m" -ForegroundColor Cyan }
function OK($m)   { Write-Host "[OK] $m" -ForegroundColor Green }
function Fail($m) { Write-Host "[X] $m" -ForegroundColor Red }

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path

# ---------- 1. Найти папку игры ----------
Step 'Поиск папки игры...'
if (-not $GamePath) {
    $candidates = @(
        'D:\SteamLibrary\steamapps\common\NekoConne',
        'C:\Program Files (x86)\Steam\steamapps\common\NekoConne',
        'C:\Program Files\Steam\steamapps\common\NekoConne'
    )
    foreach ($c in $candidates) {
        if (Test-Path (Join-Path $c 'NekoConne.exe')) { $GamePath = $c; break }
    }
}
if (-not $GamePath -or -not (Test-Path (Join-Path $GamePath 'NekoConne.exe'))) {
    Fail 'Папка игры не найдена. Укажите: .\INSTALL.ps1 -GamePath "D:\...\NekoConne"'
    exit 1
}
$GamePath = (Resolve-Path $GamePath).Path
OK "Папка игры: $GamePath"

# ---------- 2. Проверка файлов игры ----------
Step 'Проверка файлов игры...'
foreach ($f in 'NekoConne.exe', 'UnityPlayer.dll', 'GameAssembly.dll') {
    if (-not (Test-Path (Join-Path $GamePath $f))) { Fail "Не найден '$f'. Это не папка игры."; exit 1 }
}
OK 'Файлы игры найдены.'

# ---------- 3. Резервная копия (на случай, если version.dll уже был) ----------
Step 'Резервное копирование...'
$backup = Join-Path $scriptDir 'Backup_Ru'
$existing = Join-Path $GamePath 'version.dll'
if (Test-Path $existing) {
    New-Item -ItemType Directory -Force -Path $backup | Out-Null
    Copy-Item $existing (Join-Path $backup 'version.dll.bak') -Force
    OK 'Сохранена резервная копия version.dll (если он был не системным).'
}

# ---------- 4. Копирование файлов мода ----------
Step 'Копирование файлов мода...'
$src = Join-Path $scriptDir 'NEKOPARA_ru_INSTALL'
if (-not (Test-Path $src)) { Fail "Не найдена папка 'NEKOPARA_ru_INSTALL'."; exit 1 }
Copy-Item (Join-Path $src '*') $GamePath -Recurse -Force
OK 'Файлы скопированы.'

Write-Host ''
Write-Host 'Готово! Запустите NEKOPARA Sekai Connect через Steam.' -ForegroundColor Green
Write-Host 'Русский словарь: NekoparaRu\Russian.json (можно редактировать).' -ForegroundColor Gray

# Какая редакция установлена: строка Untranslated.txt есть только в DLL экстрактора
$dllBytes = [System.IO.File]::ReadAllBytes((Join-Path $GamePath 'version.dll'))
if ([System.Text.Encoding]::Unicode.GetString($dllBytes).Contains('Untranslated.txt')) {
    Write-Host 'Установлена сборка ЭКСТРАКТОР: непереведённые строки пишутся в NekoparaRu\Untranslated.txt' -ForegroundColor Yellow
} else {
    Write-Host 'Установлена ИГРОВАЯ сборка: текст из игры не собирается.' -ForegroundColor Gray
}
Write-Host 'Лог: nkr_boot.log' -ForegroundColor Gray
Write-Host 'Удаление: UNINSTALL.ps1' -ForegroundColor Gray
