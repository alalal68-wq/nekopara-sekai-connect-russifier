// ============================================================
//  Создание TMP Font Asset с кириллицей (запускается в Unity Editor)
// ============================================================
//  Зачем: TextMeshPro использует "Font Asset" (атлас глифов). Если
//  исходный TMP-шрифт игры не содержит кириллицу, русский текст может
//  отображаться квадратиками. Мод уже пытается зарегистрировать
//  динамический fallback-шрифт на основе системного Arial (всегда есть
//  в Windows). Если этого мало — соберите готовый Font Asset здесь.
//
//  Как использовать:
//  1. Откройте любой Unity-проект версии, близкой к игре (Unity 6.x).
//  2. Скопируйте этот файл в папку Assets/Editor/.
//  3. Импортируйте шрифт с кириллицей (например Tools/fonts/DejaVuSans.ttf)
//     в проект (перетащите в окно Project).
//  4. Меню: Tools -> NekoparaRu -> Create Cyrillic TMP Font Asset.
//  5. Выберите импортированный TTF и куда сохранить .asset.
//  6. Положите полученный .asset в папку мода:
//       BepInEx/plugins/NekoparaRu/Fonts/
//     и укажите его имя в Config.ini (опция Display.CustomTmpFontAsset).
// ============================================================

using UnityEngine;
using UnityEditor;
using TMPro;

namespace NekoparaRu.Tools
{
    public static class CreateCyrillicTmpFont
    {
        [MenuItem("Tools/NekoparaRu/Create Cyrillic TMP Font Asset")]
        public static void Create()
        {
            string ttfPath = EditorUtility.OpenFilePanel("Выберите TTF-шрифт с кириллицей", "", "ttf,otf");
            if (string.IsNullOrEmpty(ttfPath)) return;

            // Путь внутри проекта
            string relative = FileUtil.GetProjectRelativePath(ttfPath);
            Font font;
            if (string.IsNullOrEmpty(relative))
            {
                // файл вне проекта — импортируем копию
                string dest = "Assets/" + System.IO.Path.GetFileName(ttfPath);
                if (!AssetDatabase.LoadAssetAtPath<Font>(dest))
                {
                    System.IO.File.Copy(ttfPath, dest, true);
                    AssetDatabase.ImportAsset(dest);
                }
                font = AssetDatabase.LoadAssetAtPath<Font>(dest);
            }
            else
            {
                font = AssetDatabase.LoadAssetAtPath<Font>(relative);
            }

            if (font == null)
            {
                Debug.LogError("[NekoparaRu] Не удалось загрузить шрифт (убедитесь, что он импортирован в проект).");
                return;
            }

            // Динамический атлас: глифы добавляются по мере надобности,
            // поэтому кириллица подхватится автоматически.
            TMP_FontAsset tmpFont = TMP_FontAsset.CreateFontAsset(
                font,
                samplingPointSize: 90,
                atlasPadding: 9,
                renderMode: GlyphRenderMode.SDFAA,
                atlasWidth: 1024,
                atlasHeight: 1024,
                atlasPopulationMode: AtlasPopulationMode.Dynamic,
                enableMultiAtlasSupport: true);

            if (tmpFont == null)
            {
                Debug.LogError("[NekoparaRu] Не удалось создать TMP Font Asset.");
                return;
            }

            string outPath = EditorUtility.SaveFilePanelInProject(
                "Сохранить TMP Font Asset",
                "NekoparaRu_Cyrillic",
                "asset",
                "Сохраните Font Asset");

            if (string.IsNullOrEmpty(outPath))
            {
                Object.DestroyImmediate(tmpFont);
                return;
            }

            AssetDatabase.CreateAsset(tmpFont, outPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[NekoparaRu] TMP Font Asset создан: " + outPath);
            Selection.activeObject = tmpFont;
        }
    }
}
