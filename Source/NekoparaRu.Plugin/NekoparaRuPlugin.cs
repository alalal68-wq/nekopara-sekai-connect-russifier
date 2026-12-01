using System;
using System.IO;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using NekoparaRu.Core.Config;
using NekoparaRu.Core.Engine;
using NekoparaRu.Core.Logging;

namespace NekoparaRu.Plugin
{
    /// <summary>
    /// Главный плагин русификатора (BepInEx 6 / IL2CPP).
    /// Загружает конфиг и словарь, патчит текстовые компоненты.
    /// </summary>
    [BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
    public class NekoparaRuPlugin : BasePlugin
    {
        public static NekoparaRuPlugin Instance { get; private set; }
        public TranslationEngine Engine { get; private set; }
        public ModConfig Config { get; private set; }
        public string PluginDir { get; private set; }

        private Harmony _harmony;

        public override void Load()
        {
            Instance = this;
            try
            {
                PluginDir = Path.Combine(Paths.PluginPath, "NekoparaRu");
                var iniPath = Path.Combine(PluginDir, "Config", "Config.ini");

                Config = ModConfig.Load(iniPath);
                var logger = new ModLogger(Config.LogPath)
                {
                    MinLevel = ParseLevel(Config.LogLevel)
                };

                Engine = new TranslationEngine(Config, logger);
                Engine.Initialize();

                Log.LogInfo("[NekoparaRu] Плагин загружен. Словарь: " + Engine.Dictionary.EntryCount + " записей.");
                Log.LogInfo("[NekoparaRu] Конфиг: " + iniPath);

                PatchTextComponents();

                if (Config.EnableCyrillicSupport)
                    StartFontSupport();

                Log.LogInfo("[NekoparaRu] Готово. Режим извлечения: " +
                    (Config.EnableTextExtraction ? "ВКЛЮЧЁН" : "выключен") + ".");
            }
            catch (Exception ex)
            {
                Log.LogError("[NekoparaRu] Ошибка инициализации: " + ex);
            }
        }

        private void PatchTextComponents()
        {
            try
            {
                _harmony = new Harmony(PluginInfo.GUID);
                _harmony.PatchAll(typeof(TextPatches));
                Log.LogInfo("[NekoparaRu] Хуки текстовых компонентов установлены (TextMeshPro + uGUI Text).");
            }
            catch (Exception ex)
            {
                Log.LogError("[NekoparaRu] Не удалось установить хуки: " + ex);
            }
        }

        private void StartFontSupport()
        {
            try
            {
                AddComponent<CyrillicFontController>();
            }
            catch (Exception ex)
            {
                Log.LogWarning("[NekoparaRu] Не удалось запустить поддержку кириллицы: " + ex);
            }
        }

        private static ModLogger.Level ParseLevel(string level)
        {
            switch ((level ?? "Info").ToLowerInvariant())
            {
                case "debug": return ModLogger.Level.Debug;
                case "warn":
                case "warning": return ModLogger.Level.Warn;
                case "error": return ModLogger.Level.Error;
                default: return ModLogger.Level.Info;
            }
        }
    }
}
