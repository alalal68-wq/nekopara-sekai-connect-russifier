using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NekoparaRu.Plugin
{
    /// <summary>
    /// Обеспечивает отображение кириллицы: для текстовых компонентов, чей шрифт
    /// не содержит кириллицу, подставляет системный шрифт (Arial и др.) и/или
    /// добавляет динамический TMP fallback-шрифт.
    /// </summary>
    public class CyrillicFontController : MonoBehaviour
    {
        private Font _osFont;
        private TMP_FontAsset _tmpFallback;
        private float _timer;

        private void Update()
        {
            _timer += Time.unscaledDeltaTime;
            if (_timer < 1.0f) return;
            _timer = 0f;
            Apply();
        }

        private void EnsureFonts()
        {
            try
            {
                if (_osFont == null)
                    _osFont = Font.CreateDynamicFontFromOSFont(
                        new[] { "Arial", "Segoe UI", "Tahoma", "Verdana" }, 16);
            }
            catch { }

            try
            {
                if (_tmpFallback == null && _osFont != null)
                    _tmpFallback = TMP_FontAsset.CreateFontAsset(_osFont);
            }
            catch { }
        }

        private void Apply()
        {
            EnsureFonts();

            if (_osFont == null) return;

            // Legacy uGUI Text
            try
            {
                var texts = Resources.FindObjectsOfTypeAll<Text>();
                foreach (var t in texts)
                {
                    if (t == null || t.font == null) continue;
                    if (!t.font.HasCharacter('Я'))
                        t.font = _osFont;
                }
            }
            catch { }

            // TextMeshPro
            if (_tmpFallback == null) return;
            try
            {
                var tmpTexts = Resources.FindObjectsOfTypeAll<TMP_Text>();
                foreach (var t in tmpTexts)
                {
                    if (t == null || t.font == null) continue;
                    if (t.font.HasCharacter('Я')) continue;
                    var table = t.fallbackFontAssetTable;
                    if (table != null && !table.Contains(_tmpFallback))
                        table.Add(_tmpFallback);
                }
            }
            catch { }
        }
    }
}
