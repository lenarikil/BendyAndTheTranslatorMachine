using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Logging;
using FontChanger.Config;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;

namespace FontChanger.Core
{
    public class FontManager
    {
        private static FontManager _instance;
        public static FontManager Instance => _instance ?? (_instance = new FontManager());

        private static ManualLogSource _logger;
        public static void SetLogger(ManualLogSource logger) => _logger = logger;

        private TMP_FontAsset _defaultReplacement;
        private Material _replacementMaterial;
        private bool _initialized;
        private bool _applyingFont;

        public TMP_FontAsset DefaultReplacement => _defaultReplacement;
        public bool Initialized => _initialized;

        public bool Initialize(string fontPath)
        {
            _initialized = false;

            try
            {
                if (!File.Exists(fontPath))
                {
                    LogError($"Not found: {fontPath}");
                    return false;
                }

                LogInfo("Loading font via Unity TextCore FontEngine...");
                _defaultReplacement = CreateTMPFontAsset(fontPath, FontChangerConfig.Instance);
                if (_defaultReplacement == null)
                    return false;

                _replacementMaterial = _defaultReplacement.material;
                _initialized = true;
                LogInfo($"Initialized: asset='{_defaultReplacement.name}', glyphs={_defaultReplacement.fontInfo.CharacterCount}, material={_replacementMaterial != null}");
                return true;
            }
            catch (Exception ex)
            {
                LogError($"FATAL: {ex}");
                return false;
            }
        }

        public IEnumerator InitializeAsync(string fontPath)
        {
            Initialize(fontPath);
            yield break;
        }

        public void ApplyFontToTMPText(TMP_Text tmpText)
        {
            if (_applyingFont || tmpText == null || _defaultReplacement == null)
                return;

            try
            {
                _applyingFont = true;

                bool changed = false;
                if (tmpText.font != _defaultReplacement)
                {
                    tmpText.font = _defaultReplacement;
                    changed = true;
                }

                if (_replacementMaterial != null && tmpText.fontSharedMaterial != _replacementMaterial)
                {
                    tmpText.fontSharedMaterial = _replacementMaterial;
                    changed = true;
                }

                if (changed)
                    tmpText.SetAllDirty();
            }
            catch (Exception ex)
            {
                LogError($"ApplyFont: {ex.Message}");
            }
            finally
            {
                _applyingFont = false;
            }
        }

        public void ApplyFontToLoadedTexts()
        {
            if (_defaultReplacement == null)
                return;

            int count = 0;
            foreach (var text in Resources.FindObjectsOfTypeAll<TMP_Text>())
            {
                if (text == null)
                    continue;

                ApplyFontToTMPText(text);
                count++;
            }

            LogInfo($"Applied replacement font to loaded TMP_Text objects: {count}");
        }

        private TMP_FontAsset CreateTMPFontAsset(string fontPath, FontChangerConfig config)
        {
            try
            {
                int fontSize = Math.Max(8, config.fontSize);
                int atlasSize = Math.Max(256, config.atlasResolution);

                // Шаг 1: Загружаем шрифт через встроенный Unity TextCore FontEngine
                FontEngineError error = FontEngine.LoadFontFace(fontPath, fontSize);
                if (error != FontEngineError.Success)
                {
                    LogError($"FontEngine.LoadFontFace failed: {error}");
                    return null;
                }

                // Шаг 2: Получаем метрики шрифта
                UnityEngine.TextCore.FaceInfo fontFaceInfo = FontEngine.GetFaceInfo();

                // Шаг 3: Определяем набор символов
                string characters = config.characterSet;
                if (string.IsNullOrEmpty(characters))
                {
                    characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyzАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя0123456789 .,!?;:'-\"()@#$%&*+/<>[]{}\\|/_";
                }

                // Шаг 4: Загружаем глифы через FontEngine (public API)
                // Сначала получаем глифы без LOAD_RENDER (только метрики)
                var glyphList = new List<Glyph>();
                var glyphIndexes = new List<uint>();
                var uniqueChars = new HashSet<uint>();

                foreach (char c in characters)
                {
                    uint unicode = (uint)c;
                    if (uniqueChars.Contains(unicode))
                        continue;
                    uniqueChars.Add(unicode);

                    Glyph glyph;
                    // LOAD_DEFAULT — только метрики, без рендеринга
                    if (FontEngine.TryGetGlyphWithUnicodeValue(unicode, GlyphLoadFlags.LOAD_DEFAULT, out glyph))
                    {
                        glyphList.Add(glyph);
                        glyphIndexes.Add(glyph.index);
                    }
                }

                if (glyphList.Count == 0)
                {
                    LogError("No glyphs found in font for the specified character set");
                    return null;
                }

                LogInfo($"Found {glyphList.Count} unique glyphs in font");

                // Шаг 5: Создаём TMP_FontAsset через ScriptableObject.CreateInstance
                TMP_FontAsset fontAsset = ScriptableObject.CreateInstance<TMP_FontAsset>();
                fontAsset.name = "FontChanger_Runtime_SDF";
                fontAsset.hideFlags = HideFlags.HideAndDontSave;
                fontAsset.fontAssetType = TMP_FontAsset.FontAssetTypes.SDF;

                // Шаг 6: Конвертируем FaceInfo из FontEngine в TMPro.FaceInfo
                TMPro.FaceInfo tmpFaceInfo = new TMPro.FaceInfo();
                tmpFaceInfo.Name = Path.GetFileNameWithoutExtension(fontPath);
                tmpFaceInfo.PointSize = fontFaceInfo.pointSize;
                tmpFaceInfo.Scale = fontFaceInfo.scale;
                tmpFaceInfo.CharacterCount = glyphList.Count;
                tmpFaceInfo.LineHeight = fontFaceInfo.lineHeight;
                tmpFaceInfo.Baseline = fontFaceInfo.baseline;
                tmpFaceInfo.Ascender = fontFaceInfo.ascentLine;
                tmpFaceInfo.Descender = fontFaceInfo.descentLine;
                tmpFaceInfo.CapHeight = fontFaceInfo.capLine;
                tmpFaceInfo.CenterLine = fontFaceInfo.meanLine;
                tmpFaceInfo.SuperscriptOffset = fontFaceInfo.superscriptOffset;
                tmpFaceInfo.SubscriptOffset = fontFaceInfo.subscriptOffset;
                tmpFaceInfo.SubSize = fontFaceInfo.superscriptSize;
                tmpFaceInfo.Underline = fontFaceInfo.underlineOffset;
                tmpFaceInfo.UnderlineThickness = fontFaceInfo.underlineThickness;
                tmpFaceInfo.TabWidth = fontFaceInfo.tabWidth;
                tmpFaceInfo.Padding = 5f;
                tmpFaceInfo.AtlasWidth = atlasSize;
                tmpFaceInfo.AtlasHeight = atlasSize;

                fontAsset.AddFaceInfo(tmpFaceInfo);

                // Шаг 7: Создаём текстуру атласа
                Texture2D atlasTexture = new Texture2D(atlasSize, atlasSize, TextureFormat.Alpha8, false);
                atlasTexture.name = "FontChanger_Runtime_Atlas";
                atlasTexture.hideFlags = HideFlags.HideAndDontSave;
                atlasTexture.filterMode = FilterMode.Bilinear;
                atlasTexture.wrapMode = TextureWrapMode.Clamp;

                // Шаг 8: Упаковываем и рендерим глифы в атлас через internal TryAddGlyphsToTexture
                // Этот метод одновременно упаковывает глифы в атлас и рендерит их
                List<Glyph> glyphsAdded;
                bool packSuccess = TryAddGlyphsToTexture(glyphIndexes, atlasTexture, out glyphsAdded);

                if (!packSuccess || glyphsAdded == null || glyphsAdded.Count == 0)
                {
                    LogWarning("TryAddGlyphsToTexture failed or returned no glyphs, atlas may be empty");
                    glyphsAdded = glyphList;
                }
                else
                {
                    LogInfo($"Packed and rendered {glyphsAdded.Count} glyphs to atlas ({atlasTexture.width}x{atlasTexture.height})");
                }

                fontAsset.atlas = atlasTexture;

                // Шаг 9: Создаём TMP_Glyph[] из упакованных глифов (с реальными координатами атласа)
                var tmpGlyphList = new List<TMP_Glyph>();
                foreach (Glyph glyph in glyphsAdded)
                {
                    TMP_Glyph tmpGlyph = new TMP_Glyph();
                    tmpGlyph.id = (int)glyph.index;
                    tmpGlyph.x = glyph.glyphRect.x;
                    tmpGlyph.y = glyph.glyphRect.y;
                    tmpGlyph.width = glyph.glyphRect.width;
                    tmpGlyph.height = glyph.glyphRect.height;
                    tmpGlyph.xOffset = glyph.metrics.horizontalBearingX;
                    tmpGlyph.yOffset = glyph.metrics.horizontalBearingY;
                    tmpGlyph.xAdvance = glyph.metrics.horizontalAdvance;
                    tmpGlyph.scale = 1f;
                    tmpGlyphList.Add(tmpGlyph);
                }

                fontAsset.AddGlyphInfo(tmpGlyphList.ToArray());

                // Шаг 10: Создаём материал с SDF-шейдером
                Shader sdfShader = Shader.Find("TextMeshPro/Distance Field");
                if (sdfShader == null)
                {
                    sdfShader = Shader.Find("TextMeshPro/Mobile/Distance Field");
                }
                Material fontMaterial = new Material(sdfShader);
                fontMaterial.name = "FontChanger_Runtime_SDF_Material";
                fontMaterial.hideFlags = HideFlags.HideAndDontSave;
                fontMaterial.mainTexture = atlasTexture;
                fontMaterial.SetFloat("_FaceDilate", 0f);
                fontMaterial.SetFloat("_OutlineWidth", 0f);
                fontMaterial.SetFloat("_OutlineSoftness", 0f);
                fontMaterial.SetFloat("_GradientScale", atlasSize / (atlasSize / 4f));
                fontMaterial.SetFloat("_WeightNormal", 0f);
                fontMaterial.SetFloat("_WeightBold", 0.75f);
                fontMaterial.SetFloat("_ScaleRatioA", 1f);
                fontMaterial.SetColor("_FaceColor", Color.white);

                fontAsset.material = fontMaterial;

                // Шаг 11: Вместо ReadFontDefinition() вручную заполняем characterDictionary
                BuildCharacterDictionary(fontAsset);

                LogInfo($"Built SDF TMP_FontAsset from '{Path.GetFileName(fontPath)}': {tmpGlyphList.Count} glyphs in {atlasSize}x{atlasSize}");
                return fontAsset;
            }
            catch (Exception ex)
            {
                LogError($"CreateTMPFontAsset exception: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Вызов internal FontEngine.TryAddGlyphsToTexture через рефлексию.
        /// Этот метод одновременно упаковывает глифы в атлас и рендерит их.
        /// </summary>
        private bool TryAddGlyphsToTexture(List<uint> glyphIndexes, Texture2D atlas, out List<Glyph> glyphsAdded)
        {
            glyphsAdded = new List<Glyph>();

            try
            {
                // Ищем метод TryAddGlyphsToTexture с сигнатурой:
                // internal static bool TryAddGlyphsToTexture(List<uint>, int, GlyphPackingMode,
                //     List<GlyphRect>, List<GlyphRect>, GlyphRenderMode, Texture2D, out Glyph[])
                var tryAddMethod = typeof(FontEngine).GetMethod("TryAddGlyphsToTexture",
                    BindingFlags.Static | BindingFlags.NonPublic,
                    null,
                    new Type[]
                    {
                        typeof(List<uint>),
                        typeof(int),
                        typeof(GlyphPackingMode),
                        typeof(List<GlyphRect>),
                        typeof(List<GlyphRect>),
                        typeof(GlyphRenderMode),
                        typeof(Texture2D),
                        typeof(Glyph[]).MakeByRefType()
                    },
                    null);

                if (tryAddMethod == null)
                {
                    LogWarning("FontEngine.TryAddGlyphsToTexture(List<uint>...) not found via reflection");
                    return false;
                }

                // Подготавливаем параметры
                int padding = 4;
                GlyphPackingMode packingMode = GlyphPackingMode.BestShortSideFit;
                var freeGlyphRects = new List<GlyphRect>();
                var usedGlyphRects = new List<GlyphRect>();
                GlyphRenderMode renderMode = GlyphRenderMode.SDFAA;
                Glyph[] glyphsOut = null;

                object[] parameters = new object[]
                {
                    glyphIndexes,
                    padding,
                    packingMode,
                    freeGlyphRects,
                    usedGlyphRects,
                    renderMode,
                    atlas,
                    glyphsOut  // out parameter
                };

                bool result = (bool)tryAddMethod.Invoke(null, parameters);

                // Получаем out-параметр
                glyphsOut = (Glyph[])parameters[7];

                if (result && glyphsOut != null && glyphsOut.Length > 0)
                {
                    glyphsAdded = new List<Glyph>(glyphsOut);
                    atlas.Apply();
                    return true;
                }

                LogWarning($"TryAddGlyphsToTexture returned {result}, glyphsOut={glyphsOut?.Length ?? 0}");
                return false;
            }
            catch (Exception ex)
            {
                LogWarning($"TryAddGlyphsToTexture via reflection failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Ручное заполнение characterDictionary и связанных полей TMP_FontAsset.
        /// Заменяет ReadFontDefinition(), который в старой версии TMP падает с NRE,
        /// если не вызван AddKerningInfo().
        /// </summary>
        private void BuildCharacterDictionary(TMP_FontAsset fontAsset)
        {
            // Получаем m_glyphInfoList через рефлексию (поле private)
            var glyphInfoListField = typeof(TMP_FontAsset).GetField("m_glyphInfoList",
                BindingFlags.Instance | BindingFlags.NonPublic);
            var glyphInfoList = glyphInfoListField?.GetValue(fontAsset) as System.Collections.IList;
            if (glyphInfoList == null || glyphInfoList.Count == 0)
            {
                LogWarning("m_glyphInfoList is null or empty, cannot build character dictionary");
                return;
            }

            // Создаём characterDictionary
            var charDictField = typeof(TMP_FontAsset).GetField("m_characterDictionary",
                BindingFlags.Instance | BindingFlags.NonPublic);
            var charDict = new Dictionary<int, TMP_Glyph>();
            charDictField.SetValue(fontAsset, charDict);

            // Заполняем словарь из glyphInfoList (аналогично ReadFontDefinition строкам 124-136)
            for (int i = 0; i < glyphInfoList.Count; i++)
            {
                TMP_Glyph glyph = glyphInfoList[i] as TMP_Glyph;
                if (glyph == null) continue;

                if (!charDict.ContainsKey(glyph.id))
                {
                    charDict.Add(glyph.id, glyph);
                }
                if (glyph.scale == 0f)
                {
                    glyph.scale = 1f;
                }
            }

            // Добавляем специальные символы (пробел, NBSP, ZWSP, etc.) — как в ReadFontDefinition
            TMPro.FaceInfo faceInfo = fontAsset.fontInfo;
            if (faceInfo == null) return;

            // Пробел (32)
            if (!charDict.ContainsKey(32))
            {
                TMP_Glyph spaceGlyph = new TMP_Glyph();
                spaceGlyph.id = 32;
                spaceGlyph.x = 0f;
                spaceGlyph.y = 0f;
                spaceGlyph.width = faceInfo.Ascender / 5f;
                spaceGlyph.height = faceInfo.Ascender - faceInfo.Descender;
                spaceGlyph.xOffset = 0f;
                spaceGlyph.yOffset = faceInfo.Ascender;
                spaceGlyph.xAdvance = faceInfo.PointSize / 4f;
                spaceGlyph.scale = 1f;
                charDict.Add(32, spaceGlyph);
            }
            else
            {
                charDict[32].width = charDict[32].xAdvance;
                charDict[32].height = faceInfo.Ascender - faceInfo.Descender;
                charDict[32].yOffset = faceInfo.Ascender;
                charDict[32].scale = 1f;
            }

            // NBSP (160)
            if (!charDict.ContainsKey(160))
            {
                TMP_Glyph nbspGlyph = CloneGlyph(charDict[32]);
                charDict.Add(160, nbspGlyph);
            }

            // ZWSP (8203)
            if (!charDict.ContainsKey(8203))
            {
                TMP_Glyph zwspGlyph = CloneGlyph(charDict[32]);
                zwspGlyph.width = 0f;
                zwspGlyph.xAdvance = 0f;
                charDict.Add(8203, zwspGlyph);
            }

            // Word Joiner (8288)
            if (!charDict.ContainsKey(8288))
            {
                TMP_Glyph wjGlyph = CloneGlyph(charDict[32]);
                wjGlyph.width = 0f;
                wjGlyph.xAdvance = 0f;
                charDict.Add(8288, wjGlyph);
            }

            // Line Feed (10)
            if (!charDict.ContainsKey(10))
            {
                TMP_Glyph lfGlyph = new TMP_Glyph();
                lfGlyph.id = 10;
                lfGlyph.x = 0f;
                lfGlyph.y = 0f;
                lfGlyph.width = 10f;
                lfGlyph.height = charDict[32].height;
                lfGlyph.xOffset = 0f;
                lfGlyph.yOffset = charDict[32].yOffset;
                lfGlyph.xAdvance = 0f;
                lfGlyph.scale = 1f;
                charDict.Add(10, lfGlyph);
                if (!charDict.ContainsKey(13))
                {
                    charDict.Add(13, lfGlyph);
                }
            }

            // Tab (9)
            if (!charDict.ContainsKey(9))
            {
                TMP_Glyph tabGlyph = new TMP_Glyph();
                tabGlyph.id = 9;
                tabGlyph.x = charDict[32].x;
                tabGlyph.y = charDict[32].y;
                tabGlyph.width = charDict[32].width * fontAsset.tabSize + (charDict[32].xAdvance - charDict[32].width) * (fontAsset.tabSize - 1);
                tabGlyph.height = charDict[32].height;
                tabGlyph.xOffset = charDict[32].xOffset;
                tabGlyph.yOffset = charDict[32].yOffset;
                tabGlyph.xAdvance = charDict[32].xAdvance * fontAsset.tabSize;
                tabGlyph.scale = 1f;
                charDict.Add(9, tabGlyph);
            }

            // TabWidth
            faceInfo.TabWidth = charDict[9].xAdvance;

            // CapHeight fallback
            if (faceInfo.CapHeight == 0f && charDict.ContainsKey(65))
            {
                faceInfo.CapHeight = charDict[65].yOffset;
            }

            // Scale fallback
            if (faceInfo.Scale == 0f)
            {
                faceInfo.Scale = 1f;
            }

            // Устанавливаем пустой kerningDictionary (чтобы HasCharacter не падал)
            var kernDictField = typeof(TMP_FontAsset).GetField("m_kerningDictionary",
                BindingFlags.Instance | BindingFlags.NonPublic);
            kernDictField?.SetValue(fontAsset, new Dictionary<int, KerningPair>());

            // Устанавливаем hashCode и materialHashCode
            fontAsset.hashCode = TMP_TextUtilities.GetSimpleHashCode(fontAsset.name);
            if (fontAsset.material != null)
            {
                fontAsset.materialHashCode = TMP_TextUtilities.GetSimpleHashCode(fontAsset.material.name);
            }
        }

        /// <summary>
        /// Клонирование TMP_Glyph (аналог TMP_Glyph.Clone из оригинального TMP).
        /// </summary>
        private static TMP_Glyph CloneGlyph(TMP_Glyph source)
        {
            if (source == null) return null;
            return new TMP_Glyph
            {
                id = source.id,
                x = source.x,
                y = source.y,
                width = source.width,
                height = source.height,
                xOffset = source.xOffset,
                yOffset = source.yOffset,
                xAdvance = source.xAdvance,
                scale = source.scale
            };
        }

        private void LogInfo(string msg) => _logger?.LogInfo($"[FontManager] {msg}");
        private void LogError(string msg) => _logger?.LogError($"[FontManager] {msg}");
        private void LogWarning(string msg) => _logger?.LogWarning($"[FontManager] {msg}");
    }
}
