#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Добавляет переводы в Russian.json (безопасно для Unicode)."""
import json, sys

root = sys.argv[1] if len(sys.argv) > 1 else r'C:\Users\alala\Desktop\progect_botn\NEKOPARA_ru'
path = root + r'\Translations\Russian.json'

with open(path, 'r', encoding='utf-8') as f:
    data = json.load(f)

new = {
    # ---- Имена персонажей (нэко) ----
    "Ame": "Амэ", "Azuki": "Адзуки", "Chocola": "Шокола", "Cinnamon": "Синнамон",
    "Coconut": "Кокос", "Donut": "Донат", "Hana": "Хана", "Hime": "Химэ",
    "Kiku": "Кику", "Kuro": "Куро", "Kurumi": "Куруми", "Licorice": "Лакрица",
    "Luna": "Луна", "Maple": "Мэйпл", "Mikan": "Микан", "Mimi": "Мими",
    "Muffin": "Маффин", "Mugi": "Муги", "Natsu": "Нацу", "Rin": "Рин",
    "Ringo": "Ринго", "Sakura": "Сакура", "Sora": "Сора", "Sumomo": "Сумомо",
    "Suzu": "Судзу", "Vanilla": "Ванилла", "Yuki": "Юки", "Yuri": "Юри",
    "Yuzuha": "Юдзуха",
    # ---- UI: разделы и режимы ----
    "Affiliation": "Принадлежность", "Clubs": "Клубы", "Comm Mode": "Режим общения",
    "Concert": "Концерт", "Contest": "Конкурс", "Event": "Событие",
    "Event Stories": "Истории событий", "Gift Quests": "Задания подарков",
    "Individual": "Индивидуальный", "Main": "Главное", "Main Quest": "Главное задание",
    "Main Story": "Главная история", "Movies": "Фильмы", "Mystery House": "Дом загадок",
    "Neko Stories": "Истории нэко", "Nekos Youth Academy": "Академия юности нэко",
    "No Matching Nekos": "Нет подходящих нэко", "No movies": "Нет фильмов",
    "Parttime": "Подработка", "Profile": "Профиль", "Stills": "Кадры",
    "Switch Display": "Переключить отображение", "Tap to Enter": "Нажмите, чтобы войти",
    "Total Neko Rank": "Общий рейтинг нэко", "VR Cat Tower": "VR Кошачья башня",
    "World Cruise": "Мировой круиз", "Campaign Now On": "Идёт кампания",
    "Clear conditions to unlock.": "Условия разблокировки.",
    "Currently Owned:": "Сейчас имеется:", "COMING": "СКОРО", "SOON": "СКОРО",
    "Send": "Отправить", "home": "дом", "back": "назад",
    # ---- Диалоги (сохраняя тёплую атмосферу NEKOPARA) ----
    "And that...hehe, makes me really happy\u266a": "И это... хи-хи, меня это очень радует\u266a",
    "ask me for anything, okay?": "проси меня о чём угодно, ладно?",
    "be more useful to you,": "быть тебе полезнее,",
    "I\u2019ll support you with everything I have!": "Я поддержу тебя изо всех сил!",
    "I\u2019m going to do my best to": "Я постараюсь изо всех сил, чтобы",
    "Master, so... hee hee,": "Хозяин, так что... хи-хи,",
    "Uniforms are mysterious. When I wear one, I feel motivated somehow\u266a": "Форма — загадочная вещь. Когда я её надеваю, мне почему-то хочется стараться\u266a",
    "When I wear Soleil\u2019s uniform it makes me feel like I\u2019m part of the family.": "Когда я надеваю форму Солей, я чувствую себя частью семьи.",
    "You can look back on the journey you\u2019ve taken around the world.": "Здесь можно вспомнить путешествие по всему миру.",
    "You can look back on your memories with the Nekos.": "Здесь можно вспомнить воспоминания с нэко.",
}

data['translations'].update(new)

with open(path, 'w', encoding='utf-8') as f:
    json.dump(data, f, ensure_ascii=False, indent=2)

print(f"Добавлено {len(new)} переводов. Всего: {len(data['translations'])}")
