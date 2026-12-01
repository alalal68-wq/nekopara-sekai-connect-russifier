# ============================================================
#  Сборка двух релизов русификатора NEKOPARA (BepInEx не используется,
#  ставится нативный version.dll).
#
#    PLAYER    — только перевод, текст из игры НЕ собирается (для игроков)
#    EXTRACTOR — перевод + сбор непереведённых строк в NekoparaRu\Untranslated.txt
#
#  Запуск:  powershell -ExecutionPolicy Bypass -File build_release.ps1
#           powershell -ExecutionPolicy Bypass -File build_release.ps1 -SkipCompile   (только упаковать)
#
#  Результат:
#    Build\Player\version.dll, Build\Extractor\version.dll
#    Build\Release\NEKOPARA_RU_PLAYER.zip, Build\Release\NEKOPARA_RU_EXTRACTOR.zip
#    NEKOPARA_ru_INSTALL\version.dll           <- PLAYER (ставит INSTALL.ps1 из корня)
#    NEKOPARA_ru_INSTALL_EXTRACTOR\version.dll <- EXTRACTOR (для переводчика)
# ============================================================
param(
    [switch]$SkipCompile
)

$ErrorActionPreference = 'Stop'
$Host.UI.RawUI.WindowTitle = 'NEKOPARA Ru — сборка релизов'

function Step($m) { Write-Host "[*] $m" -ForegroundColor Cyan }
function OK($m)   { Write-Host "[OK] $m" -ForegroundColor Green }
function Fail($m) { Write-Host "[X] $m" -ForegroundColor Red; exit 1 }

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$dictDir = Join-Path $root 'Translations'
$releaseDir = Join-Path $root 'Build\Release'
$stageRoot = Join-Path $releaseDir '_stage'

$dictFiles = @('Russian.json', 'Patterns.txt', 'Glossary.json')
foreach ($f in $dictFiles) {
    if (-not (Test-Path (Join-Path $dictDir $f))) { Fail "Не найден словарь Translations\$f" }
}

# ---------- 1. Скомпилировать обе редакции ----------
if (-not $SkipCompile) {
    Step 'Компиляция version.dll (Player + Extractor)...'
    & cmd.exe /c "`"$root\build_bootstrap.bat`" all" | Out-Host
    if ($LASTEXITCODE -ne 0) { Fail "build_bootstrap.bat завершился с кодом $LASTEXITCODE" }
}

$playerDll = Join-Path $root 'Build\Player\version.dll'
$extrDll   = Join-Path $root 'Build\Extractor\version.dll'
foreach ($d in @($playerDll, $extrDll)) {
    if (-not (Test-Path $d)) { Fail "Нет собранной DLL: $d (запустите без -SkipCompile)" }
}

# Проверка, что редакции не перепутаны: строка Untranslated.txt есть только в экстракторе
$u8 = [System.Text.Encoding]::Unicode
$hasPlayer = $u8.GetString([System.IO.File]::ReadAllBytes($playerDll)).Contains('Untranslated.txt')
$hasExtr   = $u8.GetString([System.IO.File]::ReadAllBytes($extrDll)).Contains('Untranslated.txt')
if ($hasPlayer)  { Fail 'Build\Player\version.dll содержит код сбора текста — это не игровая сборка!' }
if (-not $hasExtr) { Fail 'Build\Extractor\version.dll НЕ содержит код сбора текста — это не экстрактор!' }
OK 'Проверка редакций пройдена (Player: сбора нет, Extractor: сбор есть).'

# ---------- 2. Собрать установочные папки ----------
function Build-Package([string]$name, [string]$dll, [string]$readme) {
    $stage = Join-Path $stageRoot $name
    if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
    $inst = Join-Path $stage 'NEKOPARA_ru_INSTALL'
    $modDir = Join-Path $inst 'NekoparaRu'
    New-Item -ItemType Directory -Force -Path $modDir | Out-Null

    Copy-Item $dll (Join-Path $inst 'version.dll') -Force
    foreach ($f in $dictFiles) { Copy-Item (Join-Path $dictDir $f) $modDir -Force }
    Copy-Item (Join-Path $root 'INSTALL.ps1')   $stage -Force
    Copy-Item (Join-Path $root 'UNINSTALL.ps1') $stage -Force
    Copy-Item (Join-Path $root 'README_RU.txt') $stage -Force
    if ($readme) { Copy-Item $readme $stage -Force }

    $zip = Join-Path $releaseDir "$name.zip"
    if (Test-Path $zip) { Remove-Item $zip -Force }
    Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip -CompressionLevel Optimal
    return $zip
}

Step 'Упаковка PLAYER (без сбора текста)...'
$zipP = Build-Package 'NEKOPARA_RU_PLAYER' $playerDll $null
OK $zipP

Step 'Упаковка EXTRACTOR (со сбором текста)...'
$zipE = Build-Package 'NEKOPARA_RU_EXTRACTOR' $extrDll (Join-Path $root 'README_EXTRACTOR_RU.txt')
OK $zipE

Remove-Item $stageRoot -Recurse -Force

# ---------- 3. Обновить установочные папки в корне проекта ----------
Step 'Обновление NEKOPARA_ru_INSTALL (Player) и NEKOPARA_ru_INSTALL_EXTRACTOR...'
$instPlayer = Join-Path $root 'NEKOPARA_ru_INSTALL'
$instExtr   = Join-Path $root 'NEKOPARA_ru_INSTALL_EXTRACTOR'
foreach ($d in @($instPlayer, $instExtr)) {
    New-Item -ItemType Directory -Force -Path (Join-Path $d 'NekoparaRu') | Out-Null
}
Copy-Item $playerDll (Join-Path $instPlayer 'version.dll') -Force
Copy-Item $extrDll (Join-Path $instExtr 'version.dll') -Force
foreach ($d in @($instPlayer, $instExtr)) {
    foreach ($f in $dictFiles) { Copy-Item (Join-Path $dictDir $f) (Join-Path $d "NekoparaRu\$f") -Force }
}
OK 'Готово.'

# ---------- 4. Обновить release/ в репозитории (готовые архивы для скачивания) ----------
$repoRelease = Join-Path $root 'release'
New-Item -ItemType Directory -Force -Path $repoRelease | Out-Null
Copy-Item $zipP $repoRelease -Force
Copy-Item $zipE $repoRelease -Force
OK "release/ обновлён."

Write-Host ''
Write-Host 'Итог:' -ForegroundColor Green
Write-Host "  Игровая сборка (сбора нет):   $zipP" -ForegroundColor Gray
Write-Host "  Экстрактор (сбор текста):    $zipE" -ForegroundColor Gray
Write-Host "  Ставится в игру:              NEKOPARA_ru_INSTALL\ (Player) — INSTALL.ps1 из корня" -ForegroundColor Gray
Write-Host "  Для переводчика:              NEKOPARA_ru_INSTALL_EXTRACTOR\ (Extractor)" -ForegroundColor Gray
