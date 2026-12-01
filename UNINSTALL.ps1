# ============================================================
#  Удаление русификатора NEKOPARA Sekai Connect
#  Запуск:  powershell -ExecutionPolicy Bypass -File UNINSTALL.ps1
# ============================================================
param([string]$GamePath = "")

$ErrorActionPreference = 'Stop'
$Host.UI.RawUI.WindowTitle = 'NEKOPARA Ru — удаление'

function Step($m) { Write-Host "[*] $m" -ForegroundColor Cyan }
function OK($m)   { Write-Host "[OK] $m" -ForegroundColor Green }
function Fail($m) { Write-Host "[X] $m" -ForegroundColor Red }

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path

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
    Fail 'Папка игры не найдена. Укажите: .\UNINSTALL.ps1 -GamePath "D:\...\NekoConne"'
    exit 1
}
$GamePath = (Resolve-Path $GamePath).Path
OK "Папка игры: $GamePath"

Step 'Удаление файлов мода...'
foreach ($it in 'version.dll', 'NekoparaRu', 'nkr_boot.log') {
    $p = Join-Path $GamePath $it
    if (Test-Path $p) { Remove-Item $p -Recurse -Force; OK "Удалено: $it" }
}

# Восстановить резервную копию version.dll, если она была
$backup = Join-Path $scriptDir 'Backup_Ru\version.dll.bak'
if (Test-Path $backup) {
    Copy-Item $backup (Join-Path $GamePath 'version.dll') -Force
    OK 'Восстановлена резервная копия version.dll.'
}

Write-Host ''
Write-Host 'Русификатор удалён.' -ForegroundColor Green
