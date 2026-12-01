#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Добавляет финальную порцию переводов в Russian.json."""
import json, sys

root = sys.argv[1] if len(sys.argv) > 1 else r'C:\Users\alala\Desktop\progect_botn\NEKOPARA_ru'
path = root + r'\Translations\Russian.json'

with open(path, 'r', encoding='utf-8') as f:
    data = json.load(f)

new = {
    # ---- Новые персонажи (нэко) — транслитерация имён-десертов/фруктов ----
    "Ackee": "Аки",
    "Ak dut": "Акдут",
    "Bavarois": "Баваруа",
    "Brownie": "Брауни",
    "Cannel\u00e9": "Каннеле",
    "Carambola": "Карамбола",
    "Chamoe": "Чамоэ",
    "Churro": "Чурро",
    "Cookie": "Куки",
    "Fengli": "Фэнли",
    "Fig": "Фиг",
    "Karin": "Карин",
    "Lamud": "Ламуд",
    "Marmelo": "Мармело",
    "Mayumi": "Маюми",
    "Miracle": "Миракл",
    "Mulan": "Мулан",
    "Natsume": "Нацумэ",
    "Palmyra": "Пальмира",
    "Paramita": "Парамита",
    "Pawpaw": "Паупау",
    "Sabl\u00e9": "Сабле",
    "Saffron": "Сафран",
    "Sorbet": "Сорбет",
    "Souffle": "Суфле",
    "Tsubaki": "Цубаки",
    "Yasamin": "Ясамин",
    # ---- UI: экипировка/навыки/кухня ----
    "Awakening Stage": "Стадия пробуждения",
    "Details": "Подробности",
    "In Deck": "В команде",
    "Level Cap": "Максимум уровня",
    "Level Enhancement": "Повышение уровня",
    "Remove All": "Убрать все",
    "Select the skill you want to enhance.": "Выберите навык, который хотите улучшить.",
    "Set Effects": "Эффекты набора",
    "Skill Level Up": "Повышение уровня навыка",
    "Kitchen": "Кухня",
}

# количество до
before = len(data['translations'])
data['translations'].update(new)
after = len(data['translations'])

with open(path, 'w', encoding='utf-8') as f:
    json.dump(data, f, ensure_ascii=False, indent=2)

print(f"добавлено {after - before} (до {before}, стало {after})")
