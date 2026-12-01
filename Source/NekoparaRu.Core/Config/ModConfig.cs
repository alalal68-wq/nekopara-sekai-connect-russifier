using System.IO;
using NekoparaRu.Core.Logging;

namespace NekoparaRu.Core.Config
{
    /// <summary>
    /// Настройки мода. Загружаются из Config.ini и дополняются путями.
    /// </summary>
    public class ModConfig
    {
        public bool Enabled = true;
        public string Language = "ru-RU";
        public bool UseLocalDictionary = true;
        public bool FallbackToOriginal = true;
        public bool CaseSensitive = false;
        public bool EnableTextExtraction = false;
        public bool LogTranslations = false;
        public bool EnableCyrillicSupport = true;
        public bool TrimForLookup = false;
        public string LogLevel = "Info";

        // Пути (заполняются при Load или вручную)
        public string BaseDirectory = string.Empty;
        public string TranslationsDirectory = string.Empty;
        public string LogPath = string.Empty;
        public string UntranslatedPath = string.Empty;

        public static ModConfig Load(string iniPath)
        {
            var cfg = new ModConfig();
            if (string.IsNullOrEmpty(iniPath) || !File.Exists(iniPath))
            {
                return cfg;
            }

            IniFile ini;
            try { ini = IniFile.Load(iniPath); }
            catch { ini = new IniFile(); }

            cfg.Enabled = ini.GetBool("General", "Enabled", true);
            cfg.Language = ini.Get("General", "Language", "ru-RU");
            cfg.UseLocalDictionary = ini.GetBool("General", "UseLocalDictionary", true);
            cfg.FallbackToOriginal = ini.GetBool("General", "FallbackToOriginal", true);

            cfg.CaseSensitive = ini.GetBool("Translation", "CaseSensitive", false);
            cfg.EnableTextExtraction = ini.GetBool("Translation", "EnableTextExtraction", false);
            cfg.LogTranslations = ini.GetBool("Translation", "LogTranslations", false);
            cfg.TrimForLookup = ini.GetBool("Translation", "TrimForLookup", false);

            cfg.EnableCyrillicSupport = ini.GetBool("Display", "EnableCyrillicSupport", true);

            cfg.LogLevel = ini.Get("Logging", "Level", "Info");

            // Разрешаем пути: Config.ini лежит в <Base>/Config/Config.ini
            var configDir = Path.GetDirectoryName(Path.GetFullPath(iniPath));
            cfg.BaseDirectory = configDir != null
                ? Path.GetDirectoryName(configDir)
                : Directory.GetCurrentDirectory();
            if (string.IsNullOrEmpty(cfg.BaseDirectory))
                cfg.BaseDirectory = Directory.GetCurrentDirectory();

            cfg.TranslationsDirectory = Path.Combine(cfg.BaseDirectory, "Translations");
            cfg.UntranslatedPath = Path.Combine(cfg.TranslationsDirectory, "Untranslated.json");
            cfg.LogPath = Path.Combine(cfg.BaseDirectory, "Logs", "nekopara_ru.log");

            return cfg;
        }

        /// <summary>Имя словарного файла по коду языка, напр. ru-RU -> Russian.json.</summary>
        public string ResolveDictionaryFile()
        {
            string lang = (Language ?? "ru-RU").Trim();
            string baseName;
            if (lang.StartsWith("ru")) baseName = "Russian.json";
            else if (lang.StartsWith("en")) baseName = "English.json";
            else if (lang.StartsWith("ja")) baseName = "Japanese.json";
            else baseName = lang.Replace('-', '_') + ".json";
            return Path.Combine(TranslationsDirectory, baseName);
        }
    }
}
