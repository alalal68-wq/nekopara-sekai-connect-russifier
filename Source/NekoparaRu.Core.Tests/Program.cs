using System;
using System.IO;
using System.Collections.Generic;
using NekoparaRu.Core.Config;
using NekoparaRu.Core.Dictionary;
using NekoparaRu.Core.Engine;
using NekoparaRu.Core.Extraction;
using NekoparaRu.Core.Json;
using NekoparaRu.Core.Logging;
using NekoparaRu.Core.Model;

class TestRunner
{
    static int passed = 0, failed = 0;

    static void Check(string name, bool cond)
    {
        if (cond) { passed++; Console.WriteLine("  PASS  " + name); }
        else { failed++; Console.WriteLine("  FAIL  " + name); }
    }

    static void CheckEq(string name, object expected, object actual)
    {
        bool eq = Equals(expected, actual);
        Check(name + "  (ожидалось=" + expected + ", получено=" + actual + ")", eq);
    }

    static string TempDir()
    {
        string d = Path.Combine(Path.GetTempPath(), "nkr_tests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        return d;
    }

    static int Main()
    {
        Console.WriteLine("=== NekoparaRu.Core Tests ===");
        TestSimpleJson();
        TestIniFile();
        TestDictionary();
        TestEngine();
        TestExtractor();
        TestFormatGuard();
        TestCyrillic();

        Console.WriteLine();
        Console.WriteLine("ИТОГ: passed=" + passed + " failed=" + failed);
        return failed == 0 ? 0 : 1;
    }

    static void TestSimpleJson()
    {
        Console.WriteLine("[SimpleJson]");
        var o = SimpleJson.Parse("{\"a\":1,\"b\":\"x\",\"c\":[true,null,\"y\"],\"d\":{\"e\":2.5}}");
        Check("разбор объекта", o is Dictionary<string, object>);
        var obj = (Dictionary<string, object>)o;
        CheckEq("число", 1.0, obj["a"]);
        CheckEq("строка", "x", obj["b"]);
        Check("массив", obj["c"] is List<object>);
        CheckEq("bool", true, ((List<object>)obj["c"])[0]);
        Check("null", ((List<object>)obj["c"])[1] == null);

        // unicode escape -> кириллица
        string hi = (string)SimpleJson.Parse("\"\\u041f\\u0440\\u0438\\u0432\\u0435\\u0442\"");
        CheckEq("unicode escape", "Привет", hi);

        // round-trip
        string json = SimpleJson.Serialize(obj, true);
        var obj2 = (Dictionary<string, object>)SimpleJson.Parse(json);
        CheckEq("round-trip string", "x", obj2["b"]);
        CheckEq("round-trip number", 1.0, obj2["a"]);

        // экранирование кавычек и переноса
        string esc = SimpleJson.Serialize("a\"b\nc", false);
        var parsedEsc = (string)SimpleJson.Parse(esc);
        CheckEq("escape quotes/newline", "a\"b\nc", parsedEsc);
    }

    static void TestIniFile()
    {
        Console.WriteLine("[IniFile]");
        string ini = "[General]\nEnabled=true\nLanguage=ru-RU\n\n; комментарий\n[Translation]\nCaseSensitive=false\nEnableTextExtraction=1 # включено\n";
        var f = IniFile.Parse(ini);
        CheckEq("ключ", "ru-RU", f.Get("General", "Language"));
        Check("bool true", f.GetBool("General", "Enabled"));
        Check("bool 1", f.GetBool("Translation", "EnableTextExtraction"));
        Check("bool отсутствует -> default", !f.GetBool("Translation", "CaseSensitive"));
        Check("default значение", f.Get("Nope", "X", "dflt") == "dflt");
    }

    static void TestDictionary()
    {
        Console.WriteLine("[Dictionary]");
        var d = new TranslationDictionary(false);

        // простой формат
        d.LoadFile(WriteTemp("{\"translations\":{\"New Game\":\"Новая игра\",\"Continue\":\"Продолжить\"}}"));
        CheckEq("простой формат", "Новая игра", Lookup(d, "New Game", null));
        CheckEq("case-insensitive", "Продолжить", Lookup(d, "continue", null));

        // расширенный формат с контекстом и id
        d = new TranslationDictionary(false);
        d.LoadFile(WriteTemp("{\"entries\":[" +
            "{\"original\":\"Settings\",\"translation\":\"Настройки\"}," +
            "{\"id\":\"menu.back\",\"original\":\"Back\",\"translation\":\"Назад\",\"context\":\"Main Menu\"}," +
            "{\"original\":\"Back\",\"translation\":\"Назад (в бою)\",\"context\":\"Battle\"}" +
            "]}"));
        CheckEq("глобальный перевод", "Настройки", Lookup(d, "Settings", null));
        CheckEq("по контексту Main Menu", "Назад", Lookup(d, "Back", "Main Menu"));
        CheckEq("по контексту Battle", "Назад (в бою)", Lookup(d, "Back", "Battle"));
        CheckEq("по id", "Назад", d.TryTranslateById("menu.back", out var t) ? t : null);
        // без контекста — глобального перевода "Back" нет -> null
        Check("без контекста нет перевода", Lookup(d, "Back", null) == null);
    }

    static string Lookup(TranslationDictionary d, string original, string context)
    {
        return d.TryTranslate(original, context, out var t) ? t : null;
    }

    static string WriteTemp(string content)
    {
        string p = Path.Combine(Path.GetTempPath(), "nkr_dict_" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(p, content, System.Text.Encoding.UTF8);
        return p;
    }

    static void TestEngine()
    {
        Console.WriteLine("[Engine]");
        string dir = TempDir();
        var cfg = new ModConfig
        {
            Enabled = true,
            UseLocalDictionary = true,
            CaseSensitive = false,
            TranslationsDirectory = Path.Combine(dir, "Translations"),
            UntranslatedPath = Path.Combine(dir, "Translations", "Untranslated.json"),
            LogPath = Path.Combine(dir, "Logs", "log.txt")
        };
        Directory.CreateDirectory(cfg.TranslationsDirectory);
        File.WriteAllText(Path.Combine(cfg.TranslationsDirectory, "Russian.json"),
            "{\"translations\":{\"New Game\":\"Новая игра\"}}", System.Text.Encoding.UTF8);

        var engine = new TranslationEngine(cfg);
        engine.Initialize();

        CheckEq("перевод найден", "Новая игра", engine.Translate("New Game"));
        CheckEq("перевод не найден -> оригинал", "Unknown Text", engine.Translate("Unknown Text"));
        CheckEq("null остаётся null", null, engine.Translate(null));

        cfg.Enabled = false;
        CheckEq("мод выключен -> оригинал", "New Game", engine.Translate("New Game"));
        cfg.Enabled = true;
    }

    static void TestExtractor()
    {
        Console.WriteLine("[Extractor]");
        string dir = TempDir();
        var cfg = new ModConfig
        {
            Enabled = true,
            EnableTextExtraction = true,
            TranslationsDirectory = Path.Combine(dir, "Translations"),
            UntranslatedPath = Path.Combine(dir, "Translations", "Untranslated.json"),
            LogPath = Path.Combine(dir, "Logs", "log.txt")
        };
        Directory.CreateDirectory(cfg.TranslationsDirectory);

        var engine = new TranslationEngine(cfg);
        engine.Initialize();
        engine.Translate("Hello", "Main Menu");
        engine.Translate("Hello", "Main Menu");
        engine.Translate("World", "Battle");
        engine.Translate("12345", null);      // без букв — не записывается
        engine.Translate("", null);           // пусто — не записывается
        engine.SaveExtraction();

        string json = File.ReadAllText(cfg.UntranslatedPath, System.Text.Encoding.UTF8);
        var root = (Dictionary<string, object>)SimpleJson.Parse(json);
        var entries = (List<object>)root["entries"];
        CheckEq("число уникальных строк", 2, entries.Count);

        var e0 = (Dictionary<string, object>)entries[0];
        CheckEq("count=2", 2.0, e0["count"]);
        CheckEq("статус untranslated", "untranslated", e0["status"]);
    }

    static void TestFormatGuard()
    {
        Console.WriteLine("[FormatGuard]");
        Check("корректно: {0} сохранён", FormatGuard.Validate("Урон {0}", "Damage {0}", out _));
        Check("нарушено: нет {0}", !FormatGuard.Validate("Урон {0}", "Damage", out _));
        Check("корректно: %s и %d", FormatGuard.Validate("HP %d/%d", "HP %d/%d", out _));
        Check("нарушено: нет %d", !FormatGuard.Validate("HP %d", "HP", out _));
        Check("корректно: rich-text теги", FormatGuard.Validate("<color=red>Привет</color>", "<color=red>Hi</color>", out _));
        Check("нарушено: тег потерян", !FormatGuard.Validate("<b>Hi</b>", "Hi", out _));
        Check("корректно: переносы строк", FormatGuard.Validate("A\nB", "А\nБ", out _));
        Check("нарушено: перенос строки", !FormatGuard.Validate("A\nB", "АБ", out _));
    }

    static void TestCyrillic()
    {
        Console.WriteLine("[Cyrillic]");
        string s = "Ёлка — это дерево. Заглавные АБВГД, строчные абвгд, ё.";
        string json = SimpleJson.Serialize(s, false);
        string back = (string)SimpleJson.Parse(json);
        CheckEq("кириллица round-trip (включая Ё/ё)", s, back);

        var d = new TranslationDictionary(false);
        d.AddEntry(new TranslationEntry("Ёлка", "Пихта"));
        CheckEq("регистронезависимый поиск Ё/ё", "Пихта", Lookup(d, "ёлка", null));
    }
}
