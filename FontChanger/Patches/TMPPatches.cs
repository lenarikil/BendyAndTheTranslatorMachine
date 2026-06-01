using System.Reflection;
using HarmonyLib;
using TMPro;
using FontChanger.Core;

namespace FontChanger.Patches
{
    [HarmonyPatch(typeof(TextMeshProUGUI))]
    internal static class TextMeshProUGUIPatches
    {
        [HarmonyPatch("LoadFontAsset")]
        [HarmonyPostfix]
        private static void LoadFontAssetPostfix(TextMeshProUGUI __instance)
        {
            FontManager.Instance.ApplyFontToTMPText(__instance);
        }
    }

    [HarmonyPatch(typeof(TextMeshPro))]
    internal static class TextMeshProPatches
    {
        [HarmonyPatch("LoadFontAsset")]
        [HarmonyPostfix]
        private static void LoadFontAssetPostfix(TextMeshPro __instance)
        {
            FontManager.Instance.ApplyFontToTMPText(__instance);
        }
    }

    [HarmonyPatch(typeof(TMP_Text), "font", MethodType.Setter)]
    internal static class TMP_TextFontSetterPatch
    {
        [HarmonyPostfix]
        private static void Postfix(TMP_Text __instance)
        {
            FontManager.Instance.ApplyFontToTMPText(__instance);
        }
    }
}
