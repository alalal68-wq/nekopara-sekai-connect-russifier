# ============================================================
#  Сборка плагина NekoparaRu (BepInEx 6 / IL2CPP)
# ============================================================
#  Что делает:
#   1. Находит BepInEx (уже установленный в игру или в NEKOPARA_ru_INSTALL).
#   2. Проверяет наличие сгенерированных interop-сборок игры
#      (BepInEx\interop\*.dll — они создаются автоматически при первом
#      запуске игры с установленным BepInEx).
#   3. Копирует ссылки (BepInEx core + interop) в каталоги lib/ и refs/.
#   4. Собирает NekoparaRu.Plugin.dll и кладёт его вместе с NekoparaRu.Core.dll
#      в BepInEx\plugins\NekoparaRu\.
#
#  Использование:
#     powershell -ExecutionPolicy Bypass -File build_plugin.ps1
#     powershell -ExecutionPolicy Bypass -File build_plugin.ps1 -BepInExDir "D:\SteamLibrary\steamapps\common\NekoConne\BepInEx"
# ============================================================
param(
    [string]$BepInExDir = ""
)

$ErrorActionPreference = 'Stop'
$Host.UI.RawUI.WindowTitle = 'NekoparaRu — сборка плагина'

function Step($m) { Write-Host "[*] $m" -ForegroundColor Cyan }
function OK($m)   { Write-Host "[OK] $m" -ForegroundColor Green }
function Warn($m) { Write-Host "[!] $m" -ForegroundColor Yellow }
function Fail($m) { Write-Host "[X] $m" -ForegroundColor Red }

$root = Split-Path -Parent $MyInvocation.MyCommand.Path

# ---------- 1. Найти BepInEx ----------
Step 'Поиск BepInEx...'
if (-not $BepInExDir -or -not (Test-Path (Join-Path $BepInExDir 'core'))) {
    $candidates = @(
        'D:\SteamLibrary\steamapps\common\NekoConne\BepInEx',
        'C:\Program Files (x86)\Steam\steamapps\common\NekoConne\BepInEx',
        'C:\Program Files\Steam\steamapps\common\NekoConne\BepInEx',
        (Join-Path $root 'NEKOPARA_ru_INSTALL\BepInEx')
    )
    foreach ($c in $candidates) {
        if (Test-Path (Join-Path $c 'core\BepInEx.Core.dll')) { $BepInExDir = $c; break }
    }
}
if (-not $BepInExDir -or -not (Test-Path (Join-Path $BepInExDir 'core\BepInEx.Core.dll'))) {
    Fail 'BepInEx не найден. Установите русификатор в игру (INSTALL.ps1) и укажите -BepInExDir.'
    exit 1
}
$BepInExDir = (Resolve-Path $BepInExDir).Path
OK "BepInEx: $BepInExDir"

# ---------- 2. Проверить interop-сборки ----------
Step 'Проверка interop-сборок игры...'
$interop = Join-Path $BepInExDir 'interop'
if (-not (Test-Path $interop) -or (Get-ChildItem -LiteralPath $interop -Filter *.dll -ErrorAction SilentlyContinue).Count -eq 0) {
    Fail 'Не найдены interop-сборки (BepInEx\interop\*.dll).'
    Write-Host 'Они создаются автоматически при ПЕРВОМ запуске игры с установленным BepInEx.' -ForegroundColor Yellow
    Write-Host 'Запустите игру один раз (до появления лога BepInEx\LogOutput.log), затем повторите сборку.' -ForegroundColor Yellow
    exit 1
}
OK "Interop найден: $interop"

# ---------- 3. Подготовить ссылки ----------
Step 'Подготовка ссылок (lib/ и refs/)...'
$lib = Join-Path $root 'lib'
$refs = Join-Path $root 'refs'
if (Test-Path $lib)  { Remove-Item $lib -Recurse -Force }
if (Test-Path $refs) { Remove-Item $refs -Recurse -Force }
New-Item -ItemType Directory -Force -Path $lib | Out-Null
New-Item -ItemType Directory -Force -Path $refs | Out-Null

Get-ChildItem (Join-Path $BepInExDir 'core') -Filter *.dll | Copy-Item -Destination $lib -Force
Get-ChildItem $interop -Filter *.dll | Copy-Item -Destination $refs -Force
OK "lib: $((Get-ChildItem $lib -Filter *.dll).Count) dll, refs: $((Get-ChildItem $refs -Filter *.dll).Count) dll"

# ---------- 4. Сборка ----------
Step 'Сборка NekoparaRu.Plugin.dll...'
$csproj = Join-Path $root 'Source\NekoparaRu.Plugin\NekoparaRu.Plugin.csproj'
dotnet build $csproj -c Release
if ($LASTEXITCODE -ne 0) {
    Fail "Сборка завершилась с ошибкой (код $LASTEXITCODE)."
    exit $LASTEXITCODE
}

# ---------- 5. Копирование результата ----------
Step 'Копирование DLL в BepInEx\plugins\NekoparaRu...'
$pluginBin = Join-Path $root 'Source\NekoparaRu.Plugin\bin\Release\net6.0'
$modDir = Join-Path $BepInExDir 'plugins\NekoparaRu'
New-Item -ItemType Directory -Force -Path $modDir | Out-Null

Copy-Item (Join-Path $pluginBin 'NekoparaRu.Plugin.dll') $modDir -Force
Copy-Item (Join-Path $pluginBin 'NekoparaRu.Core.dll') $modDir -Force
OK "Плагин установлен в: $modDir"

Write-Host ''
Write-Host 'Готово. Перезапустите игру через Steam.' -ForegroundColor Green
