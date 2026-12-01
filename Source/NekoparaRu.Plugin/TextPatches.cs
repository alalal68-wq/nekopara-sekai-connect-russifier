using HarmonyLib;
using TMPro;
using UnityEngine.UI;

namespace NekoparaRu.Plugin
{
    /// <summary>
    /// Перехват установки текста у TextMeshPro (TMP_Text) и у uGUI (UnityEngine.UI.Text).
    /// Каждая строка, проходящая через эти компоненты, обрабатывается движком перевода.
    /// </summary>
    internal static class TextPatches
    {
        // TextMeshPro: TMP_Text.text (сеттер set_text) — покрывает TextMeshProUGUI и TextMeshPro.
        [HarmonyPatch(typeof(TMP_Text), nameof(TMP_Text.text), MethodType.Setter)]
        private static class TmpTextPatch
        {
            private static void Prefix(ref string value)
            {
                var inst = NekoparaRuPlugin.Instance;
                if (inst?.Engine != null)
                    value = inst.Engine.Translate(value);
            }
        }

        // Legacy Unity UI Text.
        [HarmonyPatch(typeof(Text), nameof(Text.text), MethodType.Setter)]
        private static class UGuiTextPatch
        {
            private static void Prefix(ref string value)
            {
                var inst = NekoparaRuPlugin.Instance;
                if (inst?.Engine != null)
                    value = inst.Engine.Translate(value);
            }
        }
    }
}
