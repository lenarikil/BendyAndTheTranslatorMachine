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

                if (_defaultReplacement == null || _defaultReplacement.fontInfo.CharacterCount <= 1)
                {
                    LogWarning($"Primary font failed ({_defaultReplacement?.fontInfo.CharacterCount ?? 0} glyphs). Trying Arial as diagnostic...");

                    string arialPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts", "arial.ttf");
                    if (File.Exists(arialPath))
                    {
                        var arialAsset = CreateTMPFontAsset(arialPath, FontChangerConfig.Instance);
                        if (arialAsset != null && arialAsset.fontInfo.CharacterCount > 1)
                        {
                            LogInfo($"Arial diagnostic PASSED: {arialAsset.fontInfo.CharacterCount} glyphs. Pipeline works. Problem is the font file itself.");
                            LogInfo("To fix: re-download or re-convert the font. Try 'fonttools cu2qu dkdownwardfallrusbylyajka.otf -o dkdownwardfallrusbylyajka_fixed.ttf'");

                            _defaultReplacement = arialAsset;
                        }
                        else
                        {
                            int arialCount = arialAsset?.fontInfo.CharacterCount ?? 0;
                            LogError($"Arial diagnostic FAILED too: {arialCount} glyphs. FontEngine cannot render ANY font via TryAddGlyphToTexture.");

                            if (_defaultReplacement == null)
                            {
                                _defaultReplacement = arialAsset;
                            }
                        }
                    }
                    else
                    {
                        LogWarning($"Arial not found at {arialPath}");
                    }
                }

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
                int fontSize = Math.Max(8, config.fontSize * 2); // 2x for better SDF detail
                int atlasSize = Math.Max(256, config.atlasResolution * 2);

                DetectFontFormat(fontPath);

                LogInfo("Calling FontEngine.InitializeFontEngine()...");
                FontEngineError initError = FontEngine.InitializeFontEngine();
                LogInfo($"InitializeFontEngine = {initError}");

                LogInfo("Calling FontEngine.UnloadFontFace()...");
                FontEngine.UnloadFontFace();
                LogInfo("UnloadFontFace OK");

                FontEngineError error = FontEngine.LoadFontFace(fontPath, fontSize);
                if (error != FontEngineError.Success)
                {
                    LogWarning($"FontEngine.LoadFontFace(path,{fontSize}) failed: {error}, trying byte[]...");
                    try
                    {
                        byte[] fontData = File.ReadAllBytes(fontPath);
                        error = FontEngine.LoadFontFace(fontData, fontData.Length, fontSize);
                        LogInfo($"FontEngine.LoadFontFace(byte[],{fontSize}) = {error}");
                    }
                    catch (Exception ex)
                    {
                        LogError($"FontEngine.LoadFontFace(byte[]) exception: {ex.Message}");
                        return null;
                    }
                }

                if (error != FontEngineError.Success)
                {
                    LogError($"FontEngine.LoadFontFace failed for both path and byte[]: {error}");
                    return null;
                }

                LogInfo($"FontEngine face loaded. GetFaceInfo...");
                UnityEngine.TextCore.FaceInfo faceInfo = FontEngine.GetFaceInfo();
                LogInfo($"FaceInfo: name='{faceInfo.familyName}', style='{faceInfo.styleName}', pointSize={faceInfo.pointSize}, scale={faceInfo.scale:F6}, ascender={faceInfo.ascentLine}, descender={faceInfo.descentLine}, lineHeight={faceInfo.lineHeight}");

                string characters = config.characterSet;
                if (string.IsNullOrEmpty(characters))
                {
                    characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyzАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя0123456789 .,!?;:'-\"()@#$%&*+/<>[]{}\\|/_";
                }

                var glyphList = new List<Glyph>();
                var uniqueChars = new HashSet<uint>();
                var unicodeToGlyphIndex = new Dictionary<uint, uint>();

                foreach (char c in characters)
                {
                    uint unicode = (uint)c;
                    if (uniqueChars.Contains(unicode))
                        continue;
                    uniqueChars.Add(unicode);

                    Glyph glyph;
                    if (FontEngine.TryGetGlyphWithUnicodeValue(unicode, GlyphLoadFlags.LOAD_DEFAULT, out glyph))
                    {
                        glyphList.Add(glyph);
                        unicodeToGlyphIndex[unicode] = glyph.index;
                    }
                }

                if (glyphList.Count == 0)
                {
                    LogError("No glyphs found in font for the specified character set");
                    return null;
                }

                LogInfo($"Found {glyphList.Count} unique glyphs in font");

                // DIAGNOSTIC: Check a few specific glyphs
                uint[] testChars = { (uint)'A', (uint)'B', (uint)'а', (uint)'б', (uint)' ', (uint)'1' };
                foreach (uint uc in testChars)
                {
                    bool hasGlyph = unicodeToGlyphIndex.ContainsKey(uc);
                    LogInfo($"DIAG: Glyph for U+{uc:X4} ('{(char)uc}') — found={hasGlyph}" + (hasGlyph ? $", index={unicodeToGlyphIndex[uc]}" : ""));
                }

                TMP_FontAsset fontAsset = ScriptableObject.CreateInstance<TMP_FontAsset>();
                fontAsset.name = "FontChanger_Runtime_SDF";
                fontAsset.hideFlags = HideFlags.HideAndDontSave;
                fontAsset.fontAssetType = TMP_FontAsset.FontAssetTypes.SDF;

                TMPro.FaceInfo tmpFaceInfo = new TMPro.FaceInfo();
                tmpFaceInfo.Name = Path.GetFileNameWithoutExtension(fontPath);
                tmpFaceInfo.PointSize = faceInfo.pointSize;
                tmpFaceInfo.Scale = faceInfo.scale;
                tmpFaceInfo.CharacterCount = glyphList.Count;
                tmpFaceInfo.LineHeight = faceInfo.lineHeight;
                tmpFaceInfo.Baseline = faceInfo.baseline;
                tmpFaceInfo.Ascender = faceInfo.ascentLine;
                tmpFaceInfo.Descender = faceInfo.descentLine;
                tmpFaceInfo.CapHeight = faceInfo.capLine;
                tmpFaceInfo.CenterLine = faceInfo.meanLine;
                tmpFaceInfo.SuperscriptOffset = faceInfo.superscriptOffset;
                tmpFaceInfo.SubscriptOffset = faceInfo.subscriptOffset;
                tmpFaceInfo.SubSize = faceInfo.superscriptSize;
                tmpFaceInfo.Underline = faceInfo.underlineOffset;
                tmpFaceInfo.UnderlineThickness = faceInfo.underlineThickness;
                tmpFaceInfo.TabWidth = faceInfo.tabWidth;
                tmpFaceInfo.Padding = 5f;
                tmpFaceInfo.AtlasWidth = atlasSize;
                tmpFaceInfo.AtlasHeight = atlasSize;

                fontAsset.AddFaceInfo(tmpFaceInfo);

                Texture2D atlasTexture = null;
                List<Glyph> glyphsAdded = null;
                SDFAtlasGenerator.AtlasResult sdfResult = default;
                bool usingBitmapShader = false;

                var packResult = TryPackGlyphs(glyphList, ref atlasTexture, out glyphsAdded, fontPath, config, characters, atlasSize, out sdfResult);

                switch (packResult)
                {
                    case GlyphPackResult.SDFAA:
                        LogInfo($"Packed {glyphsAdded.Count} glyphs with SDFAA render mode");
                        break;
                    case GlyphPackResult.SmoothHinted:
                        LogInfo($"Packed {glyphsAdded.Count} glyphs with SMOOTH_HINTED render mode");
                        usingBitmapShader = true;
                        break;
                    case GlyphPackResult.SDFFallback:
                        LogInfo($"SDFAtlasGenerator fallback used: {sdfResult.glyphs.Length} glyphs");
                        usingBitmapShader = false;
                        break;
                    case GlyphPackResult.EmptyFallback:
                        LogWarning("Using empty atlas fallback (glyphs may show as squares)");
                        glyphsAdded = glyphList;
                        break;
                }

                // DIAGNOSTIC: Check atlas texture before assigning
                if (atlasTexture != null)
                {
                    Color firstPix = atlasTexture.GetPixel(0, 0);
                    Color midPix = atlasTexture.GetPixel(atlasTexture.width / 2, atlasTexture.height / 2);
                    Color glyphPix = atlasTexture.GetPixel(16, 16);
                    LogInfo($"DIAG: Atlas texture — {atlasTexture.width}x{atlasTexture.height}, fmt={atlasTexture.format}, " +
                        $"pix(0,0)=({firstPix.r:F3},{firstPix.g:F3},{firstPix.b:F3},{firstPix.a:F3}), " +
                        $"pix(16,16)=({glyphPix.r:F3},{glyphPix.g:F3},{glyphPix.b:F3},{glyphPix.a:F3}), " +
                        $"mid=({midPix.r:F3},{midPix.g:F3},{midPix.b:F3},{midPix.a:F3})");
                }
                else
                {
                    LogError("DIAG: atlasTexture is NULL after packing!");
                }

                fontAsset.atlas = atlasTexture;
                SetAtlasTextures(fontAsset, atlasTexture);

                int totalGlyphCount;
                if (packResult == GlyphPackResult.SDFFallback)
                {
                    fontAsset.AddGlyphInfo(sdfResult.glyphs);
                    totalGlyphCount = sdfResult.glyphs.Length;
                }
                else
                {
                    float metricsScale = 1f / faceInfo.scale;
                    var tmpGlyphList = new List<TMP_Glyph>(glyphsAdded.Count);
                    foreach (Glyph glyph in glyphsAdded)
                    {
                        if (glyph == null) continue;

                        uint matchedUnicode = 0;
                        foreach (var kvp in unicodeToGlyphIndex)
                        {
                            if (kvp.Value == glyph.index)
                            {
                                matchedUnicode = kvp.Key;
                                break;
                            }
                        }

                        TMP_Glyph tmpGlyph = new TMP_Glyph();
                        tmpGlyph.id = matchedUnicode != 0 ? (int)matchedUnicode : (int)glyph.index;
                        tmpGlyph.x = glyph.glyphRect.x;
                        tmpGlyph.y = atlasSize - glyph.glyphRect.y - glyph.glyphRect.height;
                        tmpGlyph.width = glyph.glyphRect.width;
                        tmpGlyph.height = glyph.glyphRect.height;
                        tmpGlyph.xOffset = glyph.metrics.horizontalBearingX * metricsScale;
                        tmpGlyph.yOffset = glyph.metrics.horizontalBearingY * metricsScale;
                        tmpGlyph.xAdvance = glyph.metrics.horizontalAdvance * metricsScale;
                        tmpGlyph.scale = 1f;
                        tmpGlyphList.Add(tmpGlyph);
                    }
                    fontAsset.AddGlyphInfo(tmpGlyphList.ToArray());
                    totalGlyphCount = tmpGlyphList.Count;
                }

                Shader textShader;
                if (usingBitmapShader)
                {
                    textShader = Shader.Find("TextMeshPro/Bitmap");
                    if (textShader == null)
                        textShader = Shader.Find("TextMeshPro/Mobile/Bitmap");
                }
                else
                {
                    textShader = Shader.Find("TextMeshPro/Distance Field");
                    if (textShader == null)
                        textShader = Shader.Find("TextMeshPro/Mobile/Distance Field");
                }
                Material fontMaterial = new Material(textShader);
                fontMaterial.name = "FontChanger_Runtime_Material";
                fontMaterial.hideFlags = HideFlags.HideAndDontSave;
                fontMaterial.mainTexture = atlasTexture;
                if (!usingBitmapShader)
                {
                    // Use original config fontSize for _GradientScale (not the doubled SDF resolution)
                    float gradientScale = (float)config.fontSize / Math.Max(0.001f, faceInfo.scale);
                    LogInfo($"DIAG: _GradientScale = config.fontSize({config.fontSize}) / scale({faceInfo.scale:F6}) = {gradientScale:F1}");
                    fontMaterial.SetFloat("_FaceDilate", 0f);
                    fontMaterial.SetFloat("_OutlineWidth", 0f);
                    fontMaterial.SetFloat("_OutlineSoftness", 0.15f); // slight anti-aliasing
                    fontMaterial.SetFloat("_GradientScale", gradientScale);
                    fontMaterial.SetFloat("_TextureWidth", atlasSize);
                    fontMaterial.SetFloat("_TextureHeight", atlasSize);
                    fontMaterial.SetFloat("_WeightNormal", 0f);
                    fontMaterial.SetFloat("_WeightBold", 0.75f);
                    fontMaterial.SetFloat("_ScaleRatioA", 1f);
                }
                fontMaterial.SetColor("_FaceColor", Color.white);
                fontAsset.material = fontMaterial;

                BuildCharacterDictionary(fontAsset);

                LogInfo($"Built SDF TMP_FontAsset from '{Path.GetFileName(fontPath)}': {totalGlyphCount} glyphs in {atlasSize}x{atlasSize}");
                return fontAsset;
            }
            catch (Exception ex)
            {
                LogError($"CreateTMPFontAsset exception: {ex}");
                return null;
            }
        }

        private void DetectFontFormat(string fontPath)
        {
            try
            {
                byte[] header = new byte[4];
                using (var fs = File.OpenRead(fontPath))
                {
                    int read = fs.Read(header, 0, 4);
                    if (read < 4) { LogWarning("Font file too small to detect format"); return; }
                }

                if (header[0] == 0x4F && header[1] == 0x54 && header[2] == 0x54 && header[3] == 0x4F)
                {
                    LogWarning("FONT FORMAT: OTTO (CFF/PostScript outlines) — Unity FontEngine CANNOT render CFF outlines to atlas. Font will likely fail. Convert to TrueType outlines using 'fonttools cu2qu' or 'fontforge'.");
                }
                else if (header[0] == 0x00 && header[1] == 0x01 && header[2] == 0x00 && header[3] == 0x00)
                {
                    LogInfo("Font format: TrueType (expected — FontEngine can render this)");
                }
                else if (header[0] == 0x74 && header[1] == 0x74 && header[2] == 0x63 && header[3] == 0x66)
                {
                    LogWarning("FONT FORMAT: TTC (TrueType Collection) — may need face index extraction");
                }
                else
                {
                    LogInfo($"Font header: 0x{header[0]:X2} {header[1]:X2} {header[2]:X2} {header[3]:X2} (unknown format)");
                }
            }
            catch (Exception ex)
            {
                LogWarning($"Could not detect font format: {ex.Message}");
            }
        }

        /// <summary>
        /// Рендерит глифы в текстуру атласа через рефлексию.
        /// Использует FontEngine.ResetAtlasTexture (internal) + TryAddGlyphToTexture (singular, internal).
        ///
        /// ВАЖНО: freeRects/usedRects должны быть ОБЩИМИ для всех глифов (не сбрасываются между вызовами),
        /// иначе упаковщик не знает о занятом пространстве.
        /// </summary>
        private bool TryAddGlyphsToTexturePublic(List<Glyph> glyphsToAdd, Texture2D atlas, out List<Glyph> glyphsAdded, GlyphRenderMode renderMode, int atlasSize)
        {
            glyphsAdded = null;
            bool isSmoothMode = renderMode == GlyphRenderMode.SMOOTH || renderMode == GlyphRenderMode.SMOOTH_HINTED;
            bool isSingleChannelSDF = renderMode == GlyphRenderMode.SDF || renderMode == GlyphRenderMode.SDF8;
            int padding = isSingleChannelSDF ? 8 : (isSmoothMode ? 4 : 8);

            try
            {
                // Step 1: Pack glyphs into atlas using TryPackGlyphsInAtlas
                var packMethod = typeof(FontEngine).GetMethod("TryPackGlyphsInAtlas",
                    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
                    null,
                    new Type[]
                    {
                        typeof(List<Glyph>),
                        typeof(List<Glyph>),
                        typeof(int),
                        typeof(GlyphPackingMode),
                        typeof(GlyphRenderMode),
                        typeof(int),
                        typeof(int),
                        typeof(List<GlyphRect>),
                        typeof(List<GlyphRect>)
                    },
                    null);

                if (packMethod == null)
                {
                    LogError("TryPackGlyphsInAtlas method not found");
                    return false;
                }

                var freeRects = new List<GlyphRect> { new GlyphRect(0, 0, atlasSize, atlasSize) };
                var usedRects = new List<GlyphRect>();
                var packedGlyphs = new List<Glyph>();

                object[] packParams = new object[]
                {
                    glyphsToAdd,
                    packedGlyphs,
                    padding,
                    GlyphPackingMode.BestShortSideFit,
                    renderMode,
                    atlasSize,
                    atlasSize,
                    freeRects,
                    usedRects
                };

                bool packOk = (bool)packMethod.Invoke(null, packParams);
                glyphsAdded = packedGlyphs;

                if (!packOk || packedGlyphs == null || packedGlyphs.Count == 0)
                {
                    LogWarning($"TryPackGlyphsInAtlas failed: {packedGlyphs?.Count ?? 0}/{glyphsToAdd.Count} glyphs");
                    return false;
                }

                LogInfo($"TryPackGlyphsInAtlas: packed {packedGlyphs.Count}/{glyphsToAdd.Count} glyphs");

                // Step 2: Render packed glyphs to byte buffer using RenderGlyphsToTexture(byte[], int, int)
                var renderBufferMethod = typeof(FontEngine).GetMethod("RenderGlyphsToTexture",
                    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
                    null,
                    new Type[]
                    {
                        typeof(List<Glyph>),
                        typeof(int),
                        typeof(GlyphRenderMode),
                        typeof(byte[]),
                        typeof(int),
                        typeof(int)
                    },
                    null);

                if (renderBufferMethod == null)
                {
                    LogError("RenderGlyphsToTexture(List<Glyph>,...,byte[],int,int) not found");
                    return false;
                }

                int bpp = (isSmoothMode || isSingleChannelSDF) ? 1 : 4;
                byte[] texBuffer = new byte[atlasSize * atlasSize * bpp];

                object[] renderParams = new object[]
                {
                    packedGlyphs,
                    padding,
                    renderMode,
                    texBuffer,
                    atlasSize,
                    atlasSize
                };

                object renderResult = renderBufferMethod.Invoke(null, renderParams);
                FontEngineError renderError = (FontEngineError)renderResult;

                if (renderError != FontEngineError.Success)
                {
                    LogWarning($"RenderGlyphsToTexture failed: {renderError}");
                    return false;
                }

                // Load byte buffer into the existing atlas texture via SetPixels32
                Color32[] colors = new Color32[atlasSize * atlasSize];
                for (int i = 0; i < atlasSize * atlasSize; i++)
                {
                    if (bpp >= 4)
                    {
                        int srcIdx = i * 4;
                        colors[i] = new Color32(texBuffer[srcIdx], texBuffer[srcIdx + 1], texBuffer[srcIdx + 2], texBuffer[srcIdx + 3]);
                    }
                    else
                    {
                        byte v = texBuffer[i];
                        colors[i] = new Color32(v, v, v, v);
                    }
                }
                atlas.SetPixels32(colors);
                atlas.Apply();

                // Log diagnostics for first few glyphs
                int diagCount = 0;
                foreach (var g in packedGlyphs)
                {
                    if (diagCount < 3 || diagCount == packedGlyphs.Count - 1)
                        LogInfo($"DIAG: glyph idx={g.index}, rect=({g.glyphRect.x},{g.glyphRect.y},{g.glyphRect.width},{g.glyphRect.height}), " +
                            $"metrics=({g.metrics.horizontalBearingX},{g.metrics.horizontalBearingY},{g.metrics.horizontalAdvance})");
                    diagCount++;
                }

                // DIAGNOSTIC: Dump raw SDF pixel values from buffer for first glyph in its rect
                if (packedGlyphs.Count > 0)
                {
                    var firstRect = packedGlyphs[0].glyphRect;
                    int rx = firstRect.x;
                    int ry = firstRect.y;
                    int rw = Math.Min(firstRect.width, 4);
                    int rh = Math.Min(firstRect.height, 4);
                    for (int yy = 0; yy < rh; yy++)
                    {
                        for (int xx = 0; xx < rw; xx++)
                        {
                            int px = rx + xx;
                            int py = ry + yy;
                            int idx;
                            float r, g, b, a;
                            if (bpp == 4)
                            {
                                idx = (py * atlasSize + px) * 4;
                                r = texBuffer[idx] / 255f;
                                g = texBuffer[idx + 1] / 255f;
                                b = texBuffer[idx + 2] / 255f;
                                a = texBuffer[idx + 3] / 255f;
                            }
                            else
                            {
                                idx = py * atlasSize + px;
                                a = texBuffer[idx] / 255f;
                                r = g = b = a;
                            }
                            LogInfo($"DIAG: buf[({px},{py})] = (r={r:F3},g={g:F3},b={b:F3},a={a:F3})");
                        }
                    }
                }
                LogInfo($"DIAG: Atlas after render — fmt={atlas.format}, w={atlas.width}, h={atlas.height}, bpp={bpp}");

                return true;
            }
            catch (Exception ex)
            {
                LogError($"TryPackGlyphsInAtlas/RenderGlyphsToTexture exception: {ex.Message}");
                return false;
            }
        }

        private enum GlyphPackResult { SDFAA, SmoothHinted, SDFFallback, EmptyFallback }

        private GlyphPackResult TryPackGlyphs(List<Glyph> glyphList, ref Texture2D atlas, out List<Glyph> glyphsAdded, string fontPath, FontChangerConfig config, string characters, int atlasSize, out SDFAtlasGenerator.AtlasResult sdfResult)
        {
            glyphsAdded = null;
            sdfResult = default;

            LogInfo("Trying SDFAtlasGenerator...");
            sdfResult = GenerateSDFFallback(fontPath, config, characters, atlasSize);
            if (sdfResult.atlasTexture != null && sdfResult.glyphs != null && sdfResult.glyphs.Length > 0)
            {
                atlas = sdfResult.atlasTexture;
                glyphsAdded = null;
                LogInfo($"SDFAtlasGenerator succeeded: {sdfResult.glyphs.Length} glyphs");
                // DIAGNOSTIC: Check atlas texture format and first pixel
                if (atlas != null)
                {
                    Color firstPixel = atlas.GetPixel(0, 0);
                    LogInfo($"DIAG: SDFAtlasGenerator atlas — {atlas.width}x{atlas.height}, fmt={atlas.format}, filter={atlas.filterMode}, firstPixel(r={firstPixel.r:F3},g={firstPixel.g:F3},b={firstPixel.b:F3},a={firstPixel.a:F3})");
                }
                return GlyphPackResult.SDFFallback;
            }
            LogWarning("SDFAtlasGenerator failed, trying FontEngine TryAddGlyphsToTexture...");

            GlyphRenderMode[] modesToTry = new GlyphRenderMode[]
            {
                GlyphRenderMode.SDFAA,
                GlyphRenderMode.SDF16,
                GlyphRenderMode.SDF,
                GlyphRenderMode.SMOOTH,
                GlyphRenderMode.SMOOTH_HINTED
            };

            // First try single-channel SDF (old TMP expects Alpha8). SDFAA = broken for old TMP shader.
            GlyphRenderMode[] modesPreferred = new GlyphRenderMode[]
            {
                GlyphRenderMode.SDF,
                GlyphRenderMode.SDF8,
                GlyphRenderMode.SMOOTH_HINTED,
                GlyphRenderMode.SMOOTH
            };

            foreach (var renderMode in modesPreferred)
            {
                LogInfo($"TryAddGlyphsToTexture: trying {renderMode}...");
                bool isSmoothMode = renderMode == GlyphRenderMode.SMOOTH || renderMode == GlyphRenderMode.SMOOTH_HINTED;
                bool isSingleChannelSDF = renderMode == GlyphRenderMode.SDF || renderMode == GlyphRenderMode.SDF8;
                TextureFormat texFmt = (isSmoothMode || isSingleChannelSDF) ? TextureFormat.Alpha8 : TextureFormat.RGBA32;
                atlas = new Texture2D(atlasSize, atlasSize, texFmt, false);
                atlas.name = $"FontChanger_Atlas_{renderMode}";
                atlas.hideFlags = HideFlags.HideAndDontSave;
                atlas.filterMode = FilterMode.Bilinear;
                atlas.wrapMode = TextureWrapMode.Clamp;
                atlas.Apply(); // Init GPU texture before FontEngine renders into it

                if (TryAddGlyphsToTexturePublic(glyphList, atlas, out glyphsAdded, renderMode, atlasSize) && glyphsAdded != null && glyphsAdded.Count > 1)
                {
                    LogInfo($"TryAddGlyphsToTexture SUCCEEDED with {renderMode}: {glyphsAdded.Count} glyphs");
                    return renderMode == GlyphRenderMode.SMOOTH || renderMode == GlyphRenderMode.SMOOTH_HINTED
                        ? GlyphPackResult.SmoothHinted
                        : GlyphPackResult.SDFAA;
                }

                LogWarning($"TryAddGlyphsToTexture {renderMode}: only {glyphsAdded?.Count ?? 0} glyphs");
                UnityEngine.Object.Destroy(atlas);
            }

            LogWarning("All FontEngine methods failed, using empty atlas");
            atlas = new Texture2D(atlasSize, atlasSize, TextureFormat.ARGB32, false);
            atlas.name = "FontChanger_Runtime_Atlas_Empty";
            atlas.hideFlags = HideFlags.HideAndDontSave;
            return GlyphPackResult.EmptyFallback;
        }

        private SDFAtlasGenerator.AtlasResult GenerateSDFFallback(string fontPath, FontChangerConfig config, string characterSet, int atlasSize)
        {
            try
            {
                string normalizedPath = System.IO.Path.GetFullPath(fontPath);
                LogInfo($"Loading Unity Font from: {normalizedPath}");
                Font unityFont = null;

                try
                {
                    unityFont = new Font(normalizedPath);
                }
                catch (Exception ex)
                {
                    LogWarning($"new Font(path) exception: {ex.Message}");
                }

                if (unityFont != null)
                {
                    bool hasNames = unityFont.fontNames != null && unityFont.fontNames.Length > 0;
                    int texWidth = unityFont.material != null && unityFont.material.mainTexture != null ? unityFont.material.mainTexture.width : 0;
                    LogInfo($"Unity Font loaded: name='{(hasNames ? unityFont.fontNames[0] : "?")}', textureSize={texWidth}, material={unityFont.material != null}");

                    // DIAGNOSTIC: Check if font has CFF outlines (Unity Font class can't render them)
                    if (unityFont.material != null && unityFont.material.mainTexture != null)
                    {
                        Texture2D fontTex = unityFont.material.mainTexture as Texture2D;
                        LogInfo($"DIAG: Unity Font texture — readable={fontTex?.isReadable}, fmt={fontTex?.format}, size={fontTex?.width}x{fontTex?.height}");
                    }
                    else
                    {
                        LogWarning("DIAG: Unity Font has NO material or NO texture — font likely has CFF/PostScript outlines that Unity Font class cannot rasterize");
                    }

                    if (texWidth > 0 || unityFont.material != null)
                    {
                        var generator = new SDFAtlasGenerator(unityFont, config.fontSize, atlasSize, config.sdfSpread, characterSet, _logger);
                        var result = generator.Generate();
                        if (result.atlasTexture != null && result.glyphs != null && result.glyphs.Length > 0)
                            return result;
                        LogWarning("SDFAtlasGenerator returned empty result");
                    }
                    else
                    {
                        LogWarning("Font has no texture/material — SDF cannot work");
                    }
                }
                else
                {
                    LogWarning("Failed to create Unity Font object");
                }

                return default;
            }
            catch (Exception ex)
            {
                LogWarning($"SDFAtlasGenerator exception: {ex.Message}");
                return default;
            }
        }

        private static void SetAtlasTextures(TMP_FontAsset fontAsset, Texture2D atlas)
        {
            var atlasTextField = typeof(TMP_FontAsset).GetField("m_AtlasTextures",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (atlasTextField != null)
            {
                atlasTextField.SetValue(fontAsset, new Texture2D[] { atlas });
            }
            var atlasTexturesProp = typeof(TMP_FontAsset).GetProperty("atlasTextures",
                BindingFlags.Instance | BindingFlags.Public);
            if (atlasTexturesProp != null && atlasTexturesProp.CanWrite)
            {
                atlasTexturesProp.SetValue(fontAsset, new Texture2D[] { atlas });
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

            // Устанавливаем пустой m_kerningInfo (чтобы ReadFontDefinition не падал с NRE на m_kerningInfo.kerningPairs)
            var kernInfoField = typeof(TMP_FontAsset).GetField("m_kerningInfo",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (kernInfoField != null && kernInfoField.GetValue(fontAsset) == null)
            {
                kernInfoField.SetValue(fontAsset, new KerningTable());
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

        private static void CallInternalFontEngine(string methodName, object[] args)
        {
            try
            {
                var paramTypes = Array.ConvertAll(args, a =>
                {
                    if (a == null) return typeof(object);
                    var t = a.GetType();
                    if (t == typeof(bool)) return typeof(bool);
                    if (t == typeof(int)) return typeof(int);
                    if (t == typeof(Texture2D)) return typeof(Texture2D);
                    return t;
                });

                var method = typeof(FontEngine).GetMethod(methodName,
                    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
                    null,
                    paramTypes,
                    null);

                if (method == null)
                {
                    _logger?.LogWarning($"[FontManager] FontEngine.{methodName} not found (parameter types: {string.Join(", ", Array.ConvertAll(paramTypes, t => t.Name))})");
                    return;
                }

                method.Invoke(null, args);
                _logger?.LogInfo($"[FontManager] FontEngine.{methodName} called OK");
            }
            catch (Exception ex)
            {
                _logger?.LogWarning($"[FontManager] FontEngine.{methodName} failed: {ex.InnerException?.Message ?? ex.Message}");
            }
        }
    }
}
