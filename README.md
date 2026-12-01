оту<div align="center">

<img src="docs/banner.png" alt="Русификатор NEKOPARA Sekai Connect" width="720">

# NEKOPARA Sekai Connect — Русификатор

**Полноценный офлайн-русификатор для Steam-версии NEKOPARA Sekai Connect.**
Никаких онлайн-сервисов, ключей и подписок — перевод лежит в обычном `Russian.json` рядом с игрой.

[![Игровая сборка](https://img.shields.io/badge/скачать-PLAYER%20(для%20игроков)-4c8bff?style=for-the-badge&logo=windows)](release/NEKOPARA_RU_PLAYER.zip)
[![Экстрактор](https://img.shields.io/badge/скачать-EXTRACTOR%20(для%20переводчика)-ff8c42?style=for-the-badge&logo=visualstudiocode)](release/NEKOPARA_RU_EXTRACTOR.zip)

[![Unity](https://img.shields.io/badge/Unity-6000.2.15f1%20·%20IL2CPP%20·%20x64-black?logo=unity)](docs/REPORT_RU.txt)
[![Перевод](https://img.shields.io/badge/переведено-530%20строк%20%2B%2016%20шаблонов-2ea44f)](Translations/Russian.json)
[![Офлайн](https://img.shields.io/badge/сеть-не%20требуется-brightgreen)](#-безопасность-и-что-мод-не-делает)
[![Discord](https://img.shields.io/badge/поддержка-Discord-5865F2?logo=discord&logoColor=white)](https://discord.com/invite/R4hcEfsFQq)

</div>

---

## 📖 Содержание

- [Что это такое](#-что-это-такое)
- [Скриншоты](#-скриншоты)
- [Две сборки: PLAYER и EXTRACTOR](#-две-сборки-player-и-extractor)
- [Установка за 2 минуты](#-установка-за-2-минуты)
- [Как проверить, что всё работает](#-как-проверить-что-всё-работает)
- [Хочу помочь с переводом](#-хочу-помочь-с-переводом)
- [Как это устроено (архитектура)](#-как-это-устроено-архитектура)
- [Структура репозитория](#-структура-репозитория)
- [Сборка из исходников](#-сборка-из-исходников)
- [Ограничения и безопасность](#-ограничения-и-безопасность)
- [Удаление](#-удаление)
- [Автор и ссылки](#-автор-и-ссылки)

---

## 🐾 Что это такое

NEKOPARA Sekai Connect не имеет русского языка. Этот мод добавляет его **не трогая файлы игры**: в папку с игрой кладётся один `version.dll` и папка `NekoparaRu` со словарём. При запуске мод перехватывает установку текста в интерфейсе игры (TextMeshPro и стандартный Unity UI) и подменяет английские строки русскими из словаря.

Что уже переведено: меню, кнопки, разделы (Stories, Bonds, Shop, Quests, Ranking, Items, Exchange…), всплывающие окна, уведомления, динамические строки вида `In 07 Hours → Через 7 ч.`, `Rank 12 → Ранг 12`, `Lv. 5 → Ур. 5` и т.д. — **530 строк + 16 шаблонов**, список пополняется.

---

## 📸 Скриншоты

| | |
|---|---|
| ![Предупреждение при запуске](docs/screenshot-01-warning.png) | ![Главное меню](docs/screenshot-04-menu.png) |
| Экран «Уведомление» при запуске игры | Главное меню: разделы, вкладки, «Нажмите, чтобы продолжить» |
| ![Окно объявления](docs/screenshot-02-announcement.png) | ![Список уведомлений](docs/screenshot-03-notices.png) |
| Внутриигровое объявление и кнопка Trip | Окно «Уведомления» с вкладками |

> Скриншоты сделаны в Steam-версии игры с установленной сборкой PLAYER. Часть текста в баннерах — это картинки, их мод не переводит.

---

## 🧩 Две сборки: PLAYER и EXTRACTOR

Обе собираются из **одного и того же исходного кода** и отличаются только одним — собирает ли мод текст из игры.

| | 🎮 **PLAYER** — игровая | 🔧 **EXTRACTOR** — для переводчика |
|---|---|---|
| **Кому** | Обычным игрокам | Тем, кто переводит и дополняет словарь |
| **Переводит игру** | ✅ да | ✅ да |
| **Собирает непереведённые строки** | ❌ **нет — этого кода вообще нет в DLL** | ✅ пишет их в `NekoparaRu\Untranslated.txt` |
| **Что пишет на диск** | только `nkr_boot.log` (лог загрузки) | `nkr_boot.log` + `Untranslated.txt` |
| **Первая строка лога** | `=== NekoparaRu bootstrap [PLAYER] ===` | `=== NekoparaRu bootstrap [EXTRACTOR] ===` |
| **Архив** | [`NEKOPARA_RU_PLAYER.zip`](release/NEKOPARA_RU_PLAYER.zip) | [`NEKOPARA_RU_EXTRACTOR.zip`](release/NEKOPARA_RU_EXTRACTOR.zip) |

> ⚠️ Это один и тот же файл `version.dll`. Ставить обе сборки одновременно нельзя — только одну из двух.

---

## 📥 Установка за 2 минуты

**Способ 1 — автоматический (рекомендую)**

1. Скачайте **[`NEKOPARA_RU_PLAYER.zip`](release/NEKOPARA_RU_PLAYER.zip)** и распакуйте архив.
2. Запустите `INSTALL.ps1` (правый клик → *Выполнить с помощью PowerShell*). Если Windows ругается — в PowerShell перейдите в папку и выполните:
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\INSTALL.ps1
   ```
   Если игра стоит в нестандартном месте: `.\INSTALL.ps1 -GamePath "D:\Games\NekoConne"`.
3. Запустите игру через Steam **как обычно**.

**Способ 2 — руками**

1. Скачайте и распакуйте `NEKOPARA_RU_PLAYER.zip`.
2. Откройте папку, куда Steam установил игру (Steam → правый клик по игре → *Свойства* → *Установленные файлы* → *Просмотреть локальные файлы`). Обычно это:
   `C:\Program Files (x86)\Steam\steamapps\common\NekoConne`
3. Скопируйте туда **содержимое** папки `NEKOPARA_ru_INSTALL` из архива. Должно получиться так:
   ```
   NekoConne\
   ├── NekoConne.exe          ← файл игры (не трогаем)
   ├── version.dll            ← мод
   └── NekoparaRu\
       ├── Russian.json       ← словарь перевода
       ├── Patterns.txt       ← шаблоны для динамических строк
       └── Glossary.json      ← глоссарий имён и терминов
   ```
4. Запустите игру через Steam.

**Требования:** Windows 10/11 x64, Steam-версия игры. BepInEx, MelonLoader и прочие загрузчики **не нужны** — мод сам загружается через `version.dll`.

---

## ✅ Как проверить, что всё работает

После запуска игры в её папке появится `nkr_boot.log`. Откройте его:

| Что видите | Что это значит |
|---|---|
| `=== NekoparaRu bootstrap [PLAYER] ===` | Мод загрузился, стоит игровая сборка ✅ |
| `dict: loaded 530 entries` | Словарь прочитан ✅ |
| `hooking TMP_Text.set_text methodPointer=...` и `hooks installed: tmp=... ugui=...` | Перехват текста установлен ✅ |
| `TRANSLATE: "Shop" -> "Магазин"` | Идёт замена текста ✅ |

В самом меню игры **Shop → Магазин**, **Quests → Задания**, **Menu → Меню**. Если строки остались английскими — их ещё нет в словаре (см. раздел [«Хочу помочь с переводом»](#-хочу-помочь-с-переводом)).

---

## 🌐 Хочу помочь с переводом

1. Поставьте сборку **[`EXTRACTOR`](release/NEKOPARA_RU_EXTRACTOR.zip)** так же, как игровую (через её `INSTALL.ps1`).
2. Запустите игру и походите по экранам, которые хотите перевести. Всё, что пока без перевода, будет попадать в:
   ```
   <папка игры>\NekoparaRu\Untranslated.txt
   ```
   Файл обновляется раз в 30 секунд и **дополняется между запусками** — ничего не потеряется.
3. Откройте [`Translations/Russian.json`](Translations/Russian.json) и добавьте строки в формат:
   ```json
   {
     "translations": {
       "Stories": "Истории",
       "Shop": "Магазин",
       "Новая английская строка": "Новый русский перевод"
     }
   }
   ```
   Для строк с числом/словом внутри — шаблоны в [`Patterns.txt`](Translations/Patterns.txt), где `{0}` — подставляемое значение:
   ```
   In {0} Hours|Через {0} ч.
   Rank {0}|Ранг {0}
   ```
4. Положите обновлённые файлы в `<папка игры>\NekoparaRu\` и перезапустите игру. Переведённые строки исчезнут из `Untranslated.txt`.
5. Готовые переводы можно предложить через Pull Request или в [Discord](https://discord.com/invite/R4hcEfsFQq) — они попадут в следующий релиз.

Подробности и ограничения сбора — в [`README_EXTRACTOR_RU.txt`](README_EXTRACTOR_RU.txt), правила оформления — в [`Translations/README_TRANSLATION.txt`](Translations/README_TRANSLATION.txt).

---

## 🏗️ Как это устроено (архитектура)

### Почему не BepInEx

Код игры (`GameAssembly.dll`) **упакован на диске** и распаковывается только в памяти: секции `.text`/`il2cpp` занимают в файле 4 КБ вместо десятков мегабайт. Из-за этого Cpp2IL, BepInEx и MelonLoader не находят код-регистрацию (`codereg=0x0 metareg=0x0`). Подробный разбор — в [`docs/REPORT_RU.txt`](docs/REPORT_RU.txt).

Поэтому мод сделан как **нативная DLL-прокси**, которая не нуждается в распаковке игры на диске.

### Загрузка: подмена `version.dll`

`UnityPlayer.dll` импортирует системную `version.dll`. Windows сначала ищет DLL рядом с exe, поэтому достаточно положить свой `version.dll` в папку игры:

```
NekoConne.exe → UnityPlayer.dll → version.dll (наша)
                                    ├── форвардит 16 функций GetFileVersionInfo*/VerQueryValue* в системную version.dll
                                    └── DllMain: запускает поток boot_thread
```

Игра при этом работает как будто ничего не менялось — все запросы к `version.dll` честно уходят в системную библиотеку.

### Загрузочный поток (`boot_thread`)

```
Sleep 15 с (игра должна распаковать GameAssembly.dll в память)
  │
  ├─ загружает NekoparaRu\Russian.json   → динамический словарь (до 4096 записей)
  ├─ загружает NekoparaRu\Patterns.txt   → шаблоны "Оригинал {0}|Перевод {0}"
  ├─ [только EXTRACTOR] читает Untranslated.txt, чтобы не потерять прошлый сбор
  │
  ├─ GetModuleHandle("GameAssembly.dll")
  ├─ il2cpp_domain_get() → il2cpp_thread_attach()
  ├─ il2cpp_domain_get_assemblies() → находит Unity.TextMeshPro.dll и UnityEngine.UI.dll
  ├─ il2cpp_class_from_name() → il2cpp_class_get_method_from_name("set_text")
  └─ читает methodPointer из MethodInfo и ставит detour на:
        TMPro.TMP_Text.set_text        (TextMeshPro, TextMeshProUGUI)
        UnityEngine.UI.Text.set_text   (старый uGUI)
```

### Перехват текста

Для каждого вызова `set_text`:

```
Il2CppString (UTF-16) → UTF-8
  │
  ├─ отладочные строки (CameraPosition:, World:, ID: …)?      → пропускаем
  ├─ нет букв, только цифры/символы?                            → пропускаем
  ├─ есть в словаре Russian.json?                               → TRANSLATE: подмена
  ├─ rich-text вида <size=24>Ame</size>?                        → переводим текст внутри тегов, теги сохраняем
  ├─ подходит под шаблон Patterns.txt ("In {0} Hours")?         → PATTERN: подставляем {0} в русский шаблон
  └─ [только EXTRACTOR] перевод не найден                       → запись в Untranslated.txt
```

Запись файла идёт **не внутри хука**, а в отдельном потоке раз в 30 секунд — запись из хука приводила к падению `0xc0000409`. Detour — 14-байтовый `jmp [rip+0]` с собственным мини-дизассемблером длины инструкций x64 (ModRM/SIB/disp) для сборки trampoline.

### Две сборки — один исходник

Сбор текста обёрнут в `#if NKR_COLLECT_TEXT` в [`Source/NativeBootstrap/version_proxy.cpp`](Source/NativeBootstrap/version_proxy.cpp). В игровой сборке (`NKR_COLLECT_TEXT=0`) компилятор **физически вырезает** массив на 2 МБ, поток записи, чтение и запись `Untranslated.txt` — это не «выключенный флаг», а другого кода в DLL просто нет.

```
              build_bootstrap.bat
              ┌──────────────────────┐
version_proxy.cpp ──/DNKR_COLLECT_TEXT=0──▶ Build\Player\version.dll     (170 КБ, 16 экспортов)
              └──/DNKR_COLLECT_TEXT=1──▶ Build\Extractor\version.dll   (172 КБ, 16 экспортов)
                                              │
                              build_release.ps1: проверка + словари + INSTALL.ps1 → release\*.zip
```

### Экспериментальная C#-ветка

В `Source/NekoparaRu.Core` и `Source/NekoparaRu.Plugin` лежит альтернативная реализация на C# под BepInEx 6 (движок перевода, словарь, сборщик строк, подмена шрифтов для кириллицы, тесты). Она **не используется в релизе**, потому что BepInEx на упакованной игре не запускается, но код сохранён: движок перевода закончен и покрыт тестами, и если игра когда-нибудь перестанет быть упакованной — это готовая основа для BepInEx-версии.

---

## 📁 Структура репозитория

```
nekopara-sekai-connect-russifier/
├── README.md                        ← вы здесь
├── release/                         ← готовые архивы для скачивания
│   ├── NEKOPARA_RU_PLAYER.zip           игровая сборка (для игроков)
│   └── NEKOPARA_RU_EXTRACTOR.zip        экстрактор (для переводчика)
├── Source/
│   ├── NativeBootstrap/             ← ОСНОВНОЙ КОД: version_proxy.cpp + version.def
│   ├── NekoparaRu.Core/             ← C# движок перевода (эксперимент, BepInEx)
│   ├── NekoparaRu.Plugin/           ← C# BepInEx-плагин (эксперимент)
│   └── NekoparaRu.Core.Tests/       ← тесты движка
├── Translations/                    ← словарь, шаблоны, глоссарий (исходники перевода)
│   ├── Russian.json                     все переводы
│   ├── Patterns.txt                     динамические шаблоны
│   ├── Glossary.json                    имена и термины
│   ├── OriginalStrings.json             извлечённые оригиналы
│   └── README_TRANSLATION.txt           как оформлять перевод
├── Tools/                           ← вспомогательные скрипты (Python): разбор PE, извлечение строк, сборка каталога
├── docs/                            ← баннер, скриншоты, отчёты по исследованию игры
├── build_bootstrap.bat              ← компиляция version.dll (player | extractor | all)
├── build_release.ps1                ← полная сборка: обе DLL + два zip + release/
├── build_plugin.ps1                 ← сборка C# BepInEx-плагина (эксперимент)
├── INSTALL.ps1 / UNINSTALL.ps1      ← установка / удаление мода в игру
├── README_RU.txt                    ← текстовый README (кладётся в архивы)
└── README_EXTRACTOR_RU.txt          ← инструкция для экстрактора (кладётся в архив)
```

---

## 🔨 Сборка из исходников

**Что нужно:** Windows x64, [Visual Studio 2022 Build Tools](https://visualstudio.microsoft.com/visual-cpp-build-tools/) (компонент *«Разработка классических приложений на C++»* — в нём `cl.exe` и Windows SDK). Для C#-ветки — .NET 6 SDK (не обязательно).

```bat
:: только игровая сборка        -> Build\Player\version.dll
build_bootstrap.bat player

:: только экстрактор            -> Build\Extractor\version.dll
build_bootstrap.bat extractor

:: обе DLL + словари + INSTALL.ps1 -> Build\Release\*.zip и release\*.zip
powershell -ExecutionPolicy Bypass -File build_release.ps1
```

`build_release.ps1` также проверяет, что редакции не перепутаны: строка `Untranslated.txt` должна присутствовать только в DLL экстрактора, иначе сборка останавливается.

Изменения в `Russian.json` / `Patterns.txt` **не требуют пересборки** — просто положите файлы в `<папка игры>\NekoparaRu\` и перезапустите игру.

---

## 🛡️ Ограничения и безопасность

**Мод НЕ изменяет и не трогает:** сетевые запросы, серверную логику, платежи, прогресс, достижения, DRM, античит, авторизацию. Файлы игры не патчатся — только добавляются `version.dll` и папка `NekoparaRu`. Мод полностью офлайн: ни одного сетевого вызова.

**Ограничения:**
- Переводится строковый текст, который игра выводит через TextMeshPro / Unity UI. Текст, нарисованный в картинках, текстурах или видео, не переводится.
- Динамические строки с несколькими параметрами требуют нового шаблона в `Patterns.txt`.
- Полнота словаря зависит от того, сколько экранов пройдено сборщиком строк — вы можете помочь, см. раздел [«Хочу помочь с переводом»](#-хочу-помочь-с-переводом).
- После крупного обновления игры (смена Unity/IL2CPP) адреса `set_text` ищутся заново по именам, поэтому обычно ничего пересобирать не нужно; если мод перестал работать — откройте `nkr_boot.log` и создайте Issue с его содержимым.

---

## 🗑️ Удаление

Запустите `UNINSTALL.ps1` из архива или просто удалите из папки игры:

```
version.dll
NekoparaRu\
nkr_boot.log
```

После этого игра снова полностью оригинальная.

---

## 👤 Автор и ссылки

<div align="center">

**bugcrack1** — разработчик русификатора

[![Discord](https://img.shields.io/badge/Поддержка-Discord-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://discord.com/invite/R4hcEfsFQq)
[![YouTube](https://img.shields.io/badge/YouTube-@python--v7-FF0000?style=for-the-badge&logo=youtube&logoColor=white)](https://www.youtube.com/@python-v7)
[![DonationAlerts](https://img.shields.io/badge/Поддержать-DonationAlerts-F96854?style=for-the-badge&logo=buymeacoffee&logoColor=white)](https://www.donationalerts.com/r/bugcrack1)

💬 **Discord-сервер поддержки:** https://discord.com/invite/R4hcEfsFQq — вопросы, баги, предложения по переводу
📺 **YouTube:** https://www.youtube.com/@python-v7 — видео по разработке модов
💰 **Донаты:** https://www.donationalerts.com/r/bugcrack1 — если русификатор пригодился

</div>

---

<div align="center">
<sub>NEKOPARA © NEKO WORKs / Sekai Project. Это неофициальный фанатский мод, не связанный с правообладателями.<br>Покупайте игру в Steam — поддержите разработчиков.</sub>
</div>
