using System.Collections;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using FontChanger.Config;
using FontChanger.Core;

namespace FontChanger
{
    [BepInPlugin("com.fontchanger.mod", "Font Changer", "1.0.0")]
    public class FontChangerPlugin : BaseUnityPlugin
    {
        private Harmony _harmony;

        private void Awake()
        {
            FontChangerConfig.SetLogger(Logger);
            FontManager.SetLogger(Logger);
        }

        private IEnumerator Start()
        {
            yield return null; // wait one frame so Unity can initialize font rendering resources

            var config = FontChangerConfig.Instance;
            string fontPath = FontChangerConfig.ResolveFontPath(config.defaultFontPath);
            Logger.LogInfo($"Resolved font path: {fontPath}");

            if (string.IsNullOrEmpty(fontPath) || !System.IO.File.Exists(fontPath))
            {
                Logger.LogError($"Font not found: {config.defaultFontPath}");
                yield break;
            }

            Logger.LogInfo($"Loading font: {fontPath}");

            yield return StartCoroutine(FontManager.Instance.InitializeAsync(fontPath));
            if (!FontManager.Instance.Initialized)
            {
                Logger.LogError("FontManager initialization failed - check [FontManager] and [SDF] logs above");
                yield break;
            }

            _harmony = new Harmony("com.fontchanger.mod");
            _harmony.PatchAll(typeof(FontChangerPlugin).Assembly);
            FontManager.Instance.ApplyFontToLoadedTexts();
            SceneManager.sceneLoaded += OnSceneLoaded;
            StartCoroutine(ScanForTextsContinuously());
            Logger.LogInfo("Font Changer loaded. Patches applied.");
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            FontManager.Instance.ApplyFontToLoadedTexts();
        }

        private IEnumerator ScanForTextsContinuously()
        {
            yield return new WaitForSeconds(1f);
            while (true)
            {
                int count = 0;
                var texts = Resources.FindObjectsOfTypeAll<TMP_Text>();
                foreach (var text in texts)
                {
                    if (text == null) continue;
                    if (text.font != FontManager.Instance.DefaultReplacement)
                    {
                        FontManager.Instance.ApplyFontToTMPText(text);
                        count++;
                    }
                }
                if (count > 0)
                {
                    Logger.LogInfo($"Late font application: {count} TMP_Text objects updated");
                }
                yield return new WaitForSeconds(1.5f);
            }
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }
    }
}
