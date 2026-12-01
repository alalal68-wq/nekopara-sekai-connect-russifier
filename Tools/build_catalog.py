#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Генерация каталога локализации (OriginalStrings.json) и отчёта о покрытии
из Russian.json + Untranslated.txt. READ-ONLY, пишет только в проект.
"""
import json, os, sys
from collections import OrderedDict

def main():
    root = sys.argv[1] if len(sys.argv) > 1 else r'C:\Users\alala\Desktop\progect_botn\NEKOPARA_ru'
    dict_path = os.path.join(root, 'Translations', 'Russian.json')
    untr_path = os.path.join(root, 'Translations', 'Untranslated.txt')
    game_untr = r'D:\SteamLibrary\steamapps\common\NekoConne\NekoparaRu\Untranslated.txt'

    # 1. Читаем словарь
    with open(dict_path, 'r', encoding='utf-8') as f:
        data = json.load(f)
    translations = data.get('translations', {})
    translated = {k: v for k, v in translations.items() if v}

    # 2. Читаем непереведённые строки (из игры, если есть; иначе из проекта)
    untranslated = []
    src = game_untr if os.path.exists(game_untr) else untr_path
    if os.path.exists(src):
        with open(src, 'r', encoding='utf-8') as f:
            # каждая запись может быть многострочной? нет — каждая строка = одна запись
            untranslated = [l.rstrip('\n') for l in f if l.strip()]

    # дедуп и фильтр
    seen = set()
    untranslated_unique = []
    for s in untranslated:
        if s not in seen and s not in translated:
            seen.add(s)
            untranslated_unique.append(s)

    # 3. Каталог
    entries = []
    for orig, trans in translated.items():
        entries.append({
            'original': orig,
            'translation': trans,
            'context': '',
            'category': 'interface',
            'status': 'translated'
        })
    for orig in untranslated_unique:
        entries.append({
            'original': orig,
            'translation': '',
            'context': '',
            'category': 'unknown',
            'status': 'untranslated'
        })

    # простейшая категоризация по ключевым словам
    def categorize(s):
        sl = s.lower()
        if any(w in sl for w in ['purchase', 'buy', 'shop', 'store', 'sales', 'price', 'furniture', 'food', 'drink', 'sweet', 'stock', 'item', 'gift', 'exchange']):
            return 'store'
        if any(w in sl for w in ['quest', 'daily', 'mission', 'task', 'rank', 'reward', 'achievement']):
            return 'quests'
        if any(w in sl for w in ['story', 'chapter', 'episode', 'trip', 'memory', 'bond']):
            return 'story'
        if any(w in sl for w in ['friend', 'request', 'accept', 'deny']):
            return 'friends'
        if any(w in sl for w in ['setting', 'option', 'language', 'volume', 'quality', 'display']):
            return 'settings'
        if any(w in sl for w in ['notice', 'maintenance', 'issue', 'error', 'warning', 'confirm']):
            return 'system'
        if any(w in sl for w in ['loading', 'download', 'update']):
            return 'loading'
        if any(w in sl for w in ['?', '.', '!', 'good', 'hello', 'evening', 'morning', 'please', 'thank', 'yes', 'no']):
            return 'dialogue'
        return 'interface'

    for e in entries:
        e['category'] = categorize(e['original'])

    total = len(entries)
    done = sum(1 for e in entries if e['status'] == 'translated')
    pct = (done / total * 100) if total else 0.0

    catalog = {
        'meta': {
            'game': 'NEKOPARA Sekai Connect',
            'total': total,
            'translated': done,
            'untranslated': total - done,
            'coverage_percent': round(pct, 2)
        },
        'entries': entries
    }

    out_catalog = os.path.join(root, 'Translations', 'OriginalStrings.json')
    with open(out_catalog, 'w', encoding='utf-8') as f:
        json.dump(catalog, f, ensure_ascii=False, indent=2)

    # 4. Отчёт
    categories = {}
    for e in entries:
        categories[e['category']] = categories.get(e['category'], 0) + 1
    cat_lines = '\n'.join(f"  - {k}: {v}" for k, v in sorted(categories.items()))

    report = f"""================================================================
  NEKOPARA Sekai Connect — ОТЧЁТ О ПОЛНОТЕ ПЕРЕВОДА
  Сгенерировано автоматически: {__import__('datetime').datetime.now().strftime('%Y-%m-%d %H:%M')}
================================================================

----------------------------------------------------------------
ИТОГИ ПОКРЫТИЯ (текущий сбор)
----------------------------------------------------------------
Всего обнаружено строк: {total}
Переведено: {done}
Не переведено: {total - done}
Покрытие: {pct:.2f}%

----------------------------------------------------------------
РАСПРЕДЕЛЕНИЕ ПО КАТЕГОРИЯМ
----------------------------------------------------------------
{cat_lines}

----------------------------------------------------------------
ВАЖНЫЕ ПОЯСНЕНИЯ
----------------------------------------------------------------
* Сбор строк зависит от прохождения игры. Сейчас собраны только строки,
  которые реально встретились (титульный экран, главное меню, магазин,
  уведомление о платном контенте, часть интерфейса друзей).
* Для увеличения покрытия нужно пройти игру (открыть все разделы, диалоги,
  истории, задания, магазин, предметы), затем перевести собранные строки
  из Untranslated.txt.
* Динамические строки (счётчики, таймеры) переводятся шаблонами Patterns.txt,
  а не отдельными записями.
* Текст внутри изображений/баннеров/текстур НЕ переводится словарём —
  требует отдельной замены графических ресурсов (не выполнено).
* Полное покрытие недостижимо без прохождения всего контента (включая
  платные/событийные разделы).

================================================================
"""
    out_report = os.path.join(root, 'FULL_TRANSLATION_REPORT_RU.txt')
    with open(out_report, 'w', encoding='utf-8') as f:
        f.write(report)

    print(f"Каталог: {out_catalog}")
    print(f"Отчёт: {out_report}")
    print(f"Итого: {total} строк, переведено {done} ({pct:.2f}%)")

if __name__ == '__main__':
    main()
