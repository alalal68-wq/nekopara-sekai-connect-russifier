using System;
using NekoparaRu.Core.Config;
using NekoparaRu.Core.Dictionary;
using NekoparaRu.Core.Extraction;
using NekoparaRu.Core.Logging;

namespace NekoparaRu.Core.Engine
{
    /// <summary>
    /// Центральный движок перевода: объединяет конфиг, словарь, сбор строк и логирование.
    /// </summary>
    public class TranslationEngine
    {
        public ModConfig Config { get; }
        public TranslationDictionary Dictionary { get; }
        public StringExtractor Extractor { get; }
        public ModLogger Log { get; }

        private bool _initialized;

        public TranslationEngine(ModConfig config, ModLogger log = null)
        {
            Config = config ?? new ModConfig();
            Log = log ?? new ModLogger(null) { Enabled = false };
            Dictionary = new TranslationDictionary(Config.CaseSensitive);
            Extractor = new StringExtractor();
        }

        /// <summary>Загружает конфиг и словарь. Безопасно — ошибки логируются, мод не падает.</summary>
        public void Initialize()
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                string dictFile = Config.ResolveDictionaryFile();
                if (Config.UseLocalDictionary && !string.IsNullOrEmpty(dictFile))
                {
                    Dictionary.LoadFile(dictFile);
                    Log.Info("Словарь загружен: " + dictFile + " (записей: " + Dictionary.EntryCount + ")");
                }
            }
            catch (Exception ex)
            {
                Log.Error("Ошибка загрузки словаря", ex);
            }

            if (Config.EnableTextExtraction)
            {
                try
                {
                    Extractor.LoadExisting(Config.UntranslatedPath);
                }
                catch (Exception ex)
                {
                    Log.Error("Ошибка загрузки существующего Untranslated.json", ex);
                }
            }
        }

        public void ReloadDictionary()
        {
            try
            {
                Dictionary.Clear();
                string dictFile = Config.ResolveDictionaryFile();
                Dictionary.LoadFile(dictFile);
                Log.Info("Словарь перезагружен: " + dictFile + " (записей: " + Dictionary.EntryCount + ")");
            }
            catch (Exception ex)
            {
                Log.Error("Ошибка перезагрузки словаря", ex);
            }
        }

        /// <summary>Переводит строку. Возвращает перевод, либо исходный текст, если перевода нет.</summary>
        public string Translate(string text, string context = null)
        {
            if (text == null) return null;
            if (!Config.Enabled) return text;

            if (Config.EnableTextExtraction)
                Extractor.Record(text, context);

            if (!Config.UseLocalDictionary)
                return text;

            string lookup = Config.TrimForLookup ? text.Trim() : text;

            if (Dictionary.TryTranslate(lookup, context, out string translation))
            {
                if (Config.LogTranslations)
                    Log.Info("[TR] \"" + Sanitize(text) + "\" -> \"" + Sanitize(translation) + "\"");

                if (Config.LogTranslations && !FormatGuard.Validate(text, translation, out string warn))
                    Log.Warn("Возможно нарушено форматирование: " + warn + " | оригинал: \"" + Sanitize(text) + "\"");

                return translation;
            }

            return text; // FallbackToOriginal: всегда показываем исходный текст
        }

        /// <summary>Перевод по локализационному ID.</summary>
        public string TranslateById(string id)
        {
            if (id == null || !Config.Enabled || !Config.UseLocalDictionary) return id;
            if (Dictionary.TryTranslateById(id, out string t)) return t;
            return id;
        }

        /// <summary>Сохраняет собранные строки в Untranslated.json.</summary>
        public void SaveExtraction()
        {
            if (!Config.EnableTextExtraction) return;
            try
            {
                Extractor.Save(Config.UntranslatedPath);
                Log.Info("Собрано строк: " + Extractor.DistinctCount + " -> " + Config.UntranslatedPath);
            }
            catch (Exception ex)
            {
                Log.Error("Ошибка сохранения Untranslated.json", ex);
            }
        }

        private static string Sanitize(string s)
        {
            if (s == null) return "";
            return s.Replace("\n", "\\n").Replace("\r", "\\r");
        }
    }
}
