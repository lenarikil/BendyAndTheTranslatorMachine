using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using BepInEx.Logging;

namespace FontChanger.Core
{
    public class SDFAtlasGenerator
    {
        private readonly Font _font;
        private readonly int _fontSize;
        private readonly int _atlasResolution;
        private readonly float _sdfSpread;
        private readonly string _characterSet;
        private readonly ManualLogSource _logger;

        public SDFAtlasGenerator(Font font, int fontSize, int atlasResolution, float sdfSpread, string characterSet,
            ManualLogSource logger)
        {
            _font = font;
            _fontSize = fontSize;
            _atlasResolution = atlasResolution;
            _sdfSpread = sdfSpread;
            _characterSet = characterSet;
            _logger = logger;
        }

        public struct AtlasResult
        {
            public Texture2D atlasTexture;
            public TMP_Glyph[] glyphs;
            public FaceInfo faceInfo;
            public Dictionary<int, TMP_Glyph> characterDictionary;
        }

        public AtlasResult Generate()
        {
            try
            {
                LogInfo($"font='{_font.name}', fontSize={_fontSize}, atlas={_atlasResolution}, chars={_characterSet.Length}");

                // DIAGNOSTIC: Check font material/texture state before requesting characters
                Material fontMat = _font.material;
                Texture fontTex = fontMat?.mainTexture;
                LogInfo($"DIAG: Before RequestCharactersInTexture — material={fontMat != null}, texture={fontTex != null}, texSize={(fontTex != null ? $"{fontTex.width}x{fontTex.height}" : "N/A")}, texReadable={(fontTex is Texture2D t2d ? t2d.isReadable.ToString() : "N/A")}");

                _font.RequestCharactersInTexture(_characterSet, _fontSize, FontStyle.Normal);

                // DIAGNOSTIC: Check font texture state after requesting characters
                Material fontMatAfter = _font.material;
                Texture fontTexAfter = fontMatAfter?.mainTexture;
                LogInfo($"DIAG: After RequestCharactersInTexture — material={fontMatAfter != null}, texture={fontTexAfter != null}, texSize={(fontTexAfter != null ? $"{fontTexAfter.width}x{fontTexAfter.height}" : "N/A")}");

                var glyphDataList = new List<GlyphData>();
                int failGetCharInfo = 0;
                int failZeroSize = 0;
                foreach (char c in _characterSet)
                {
                    CharacterInfo charInfo;
                    if (!_font.GetCharacterInfo(c, out charInfo, _fontSize, FontStyle.Normal))
                    {
                        failGetCharInfo++;
                        continue;
                    }
                    if (charInfo.glyphWidth <= 0 || charInfo.glyphHeight <= 0)
                    {
                        failZeroSize++;
                        continue;
                    }

                    glyphDataList.Add(new GlyphData
                    {
                        character = c,
                        charInfo = charInfo,
                        width = charInfo.glyphWidth,
                        height = charInfo.glyphHeight
                    });
                }

                LogInfo($"DIAG: GetCharacterInfo — OK={glyphDataList.Count}, failed={failGetCharInfo}, zeroSize={failZeroSize}");
                LogInfo($"Collected {glyphDataList.Count} glyphs from font texture");

                if (glyphDataList.Count == 0)
                {
                    Texture2D checkTex = _font.material?.mainTexture as Texture2D;
                    if (checkTex != null)
                        LogWarning($"Font texture is {checkTex.width}x{checkTex.height} — font may have CFF/PostScript outlines that Unity cannot render. Convert to TrueType outlines.");
                    else
                        LogWarning("Font material or texture is null");
                    return default;
                }

                Texture2D fontAtlas = ReadFontTexture();
                if (fontAtlas == null)
                {
                    LogError("Failed to read font texture");
                    return default;
                }
                LogInfo($"Font texture read: {fontAtlas.width}x{fontAtlas.height}");

                var sdfEntries = new List<GlyphPacker.SDFGlyphEntry>();
                int failCount = 0;
                foreach (var gd in glyphDataList)
                {
                    try
                    {
                        Texture2D glyphBitmap = ExtractGlyph(fontAtlas, gd);
                        if (glyphBitmap == null) { failCount++; continue; }

                        Texture2D sdfBitmap = ComputeSDF(glyphBitmap, _sdfSpread);
                        UnityEngine.Object.Destroy(glyphBitmap);

                        if (sdfBitmap == null) { failCount++; continue; }

                        sdfEntries.Add(new GlyphPacker.SDFGlyphEntry
                        {
                            character = gd.character,
                            charInfo = gd.charInfo,
                            sdfTexture = sdfBitmap
                        });
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        if (failCount <= 3)
                            LogWarning($"SDF error for '{gd.character}': {ex.Message}");
                    }
                }

                if (failCount > 0)
                    LogInfo($"{failCount} glyphs failed SDF generation");

                LogInfo($"SDF generated for {sdfEntries.Count} glyphs");

                if (sdfEntries.Count == 0)
                {
                    LogError("No SDF entries generated");
                    return default;
                }

                var packer = new GlyphPacker(_atlasResolution, _logger);
                var packed = packer.Pack(sdfEntries);

                foreach (var entry in sdfEntries)
                    UnityEngine.Object.Destroy(entry.sdfTexture);

                UnityEngine.Object.Destroy(fontAtlas);

                var faceInfo = CreateFaceInfo();

                var glyphs = new TMP_Glyph[packed.entries.Count];
                var charDict = new Dictionary<int, TMP_Glyph>();

                for (int i = 0; i < packed.entries.Count; i++)
                {
                    var pe = packed.entries[i];
                    var glyph = new TMP_Glyph
                    {
                        id = (int)pe.character,
                        x = pe.atlasX,
                        y = pe.atlasY,
                        width = pe.atlasW,
                        height = pe.atlasH,
                        xOffset = pe.charInfo.minX,
                        yOffset = pe.charInfo.maxY,
                        xAdvance = pe.charInfo.advance,
                        scale = 1f
                    };
                    glyphs[i] = glyph;
                    charDict[(int)pe.character] = glyph;
                }

                LogInfo($"Done: {glyphs.Length} glyphs in {packed.atlas.width}x{packed.atlas.height} atlas");

                return new AtlasResult
                {
                    atlasTexture = packed.atlas,
                    glyphs = glyphs,
                    faceInfo = faceInfo,
                    characterDictionary = charDict
                };
            }
            catch (Exception ex)
            {
                LogError($"Generate EXCEPTION: {ex}");
                return default;
            }
        }

        private Texture2D ReadFontTexture()
        {
            Material fontMat = _font.material;
            if (fontMat == null) { LogError("font.material is null"); return null; }

            Texture srcTex = fontMat.mainTexture;
            if (srcTex == null) { LogError("font.material.mainTexture is null"); return null; }

            LogInfo($"Source texture: {srcTex.width}x{srcTex.height}, readable={srcTex.isReadable}, type={srcTex.GetType().Name}");

            int w = srcTex.width;
            int h = srcTex.height;

            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(srcTex, rt);

            var prev = RenderTexture.active;
            RenderTexture.active = rt;

            var readable = new Texture2D(w, h, TextureFormat.RGBA32, false);
            readable.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            readable.Apply();

            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);

            readable.hideFlags = HideFlags.HideAndDontSave;
            return readable;
        }

        private Texture2D ExtractGlyph(Texture2D atlas, GlyphData gd)
        {
            float u0 = gd.charInfo.uvBottomLeft.x;
            float v0 = gd.charInfo.uvBottomLeft.y;
            float u1 = gd.charInfo.uvTopRight.x;
            float v1 = gd.charInfo.uvTopRight.y;

            int startX = Mathf.Clamp(Mathf.FloorToInt(u0 * atlas.width), 0, atlas.width - 1);
            int startY = Mathf.Clamp(Mathf.FloorToInt(v0 * atlas.height), 0, atlas.height - 1);
            int endX = Mathf.Clamp(Mathf.CeilToInt(u1 * atlas.width), startX + 1, atlas.width);
            int endY = Mathf.Clamp(Mathf.CeilToInt(v1 * atlas.height), startY + 1, atlas.height);

            int sampleW = endX - startX;
            int sampleH = endY - startY;
            if (sampleW <= 0 || sampleH <= 0) return null;

            Color[] region = atlas.GetPixels(startX, startY, sampleW, sampleH);

            int gw = gd.width;
            int gh = gd.height;
            if (gw <= 0 || gh <= 0) return null;

            var tex = new Texture2D(gw, gh, TextureFormat.RGBA32, false);
            var pixels = new Color[gw * gh];

            for (int gy = 0; gy < gh; gy++)
            {
                for (int gx = 0; gx < gw; gx++)
                {
                    int sx = Mathf.Clamp(Mathf.FloorToInt((float)gx / gw * sampleW), 0, sampleW - 1);
                    int sy = Mathf.Clamp(Mathf.FloorToInt((float)gy / gh * sampleH), 0, sampleH - 1);
                    pixels[gy * gw + gx] = region[sy * sampleW + sx];
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private Texture2D ComputeSDF(Texture2D source, float spread)
        {
            int w = source.width;
            int h = source.height;
            if (w <= 0 || h <= 0) return null;

            var srcPixels = source.GetPixels();
            float threshold = 0.5f;

            var seedX = new int[w * h];
            var seedY = new int[w * h];
            var dist = new float[w * h];

            for (int i = 0; i < w * h; i++)
            {
                if (srcPixels[i].a >= threshold)
                {
                    seedX[i] = i % w;
                    seedY[i] = i / w;
                    dist[i] = 0;
                }
                else
                {
                    seedX[i] = -1;
                    seedY[i] = -1;
                    dist[i] = float.MaxValue;
                }
            }

            int[] offX = { 1, -1, 0, 0, 1, -1, 1, -1 };
            int[] offY = { 0, 0, 1, -1, 1, -1, -1, 1 };

            for (int step = Mathf.Max(w, h) / 2; step >= 1; step /= 2)
            {
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int idx = y * w + x;
                        if (seedX[idx] < 0) continue;

                        for (int d = 0; d < 8; d++)
                        {
                            int nx = x + offX[d] * step;
                            int ny = y + offY[d] * step;
                            if (nx < 0 || nx >= w || ny < 0 || ny >= h) continue;

                            int nIdx = ny * w + nx;
                            if (seedX[nIdx] < 0) continue;

                            float dd = (float)Math.Sqrt(
                                (seedX[nIdx] - x) * (seedX[nIdx] - x) +
                                (seedY[nIdx] - y) * (seedY[nIdx] - y)
                            );

                            if (dd < dist[idx])
                            {
                                dist[idx] = dd;
                                seedX[idx] = seedX[nIdx];
                                seedY[idx] = seedY[nIdx];
                            }
                        }
                    }
                }
            }

            var sdfPixels = new Color[w * h];
            float minSdf = 1f, maxSdf = 0f;
            for (int i = 0; i < w * h; i++)
            {
                float d = dist[i];
                float sdf;
                if (srcPixels[i].a >= threshold)
                    sdf = Mathf.Clamp01(0.5f + 0.5f * (d / spread));
                else
                    sdf = Mathf.Clamp01(0.5f - 0.5f * (d / spread));
                // DIAGNOSTIC: Store SDF in RED channel (R) for TMP Distance Field shader, not alpha!
                sdfPixels[i] = new Color(sdf, sdf, sdf, 1f);
                if (sdf < minSdf) minSdf = sdf;
                if (sdf > maxSdf) maxSdf = sdf;
            }
            LogInfo($"DIAG: ComputeSDF — w={w}, h={h}, spread={spread}, minSdf={minSdf:F3}, maxSdf={maxSdf:F3}, pixelsIn={(int)(maxSdf * w * h)}");

            var sdfTex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            sdfTex.filterMode = FilterMode.Bilinear;
            sdfTex.wrapMode = TextureWrapMode.Clamp;
            sdfTex.SetPixels(sdfPixels);
            sdfTex.Apply();
            return sdfTex;
        }

        private FaceInfo CreateFaceInfo()
        {
            string fontName = "CustomFont";
            if (_font.fontNames != null && _font.fontNames.Length > 0)
                fontName = _font.fontNames[0];

            float ascender = _fontSize;
            float descender = -_fontSize * 0.25f;

            CharacterInfo ci;
            if (_font.GetCharacterInfo('A', out ci, _fontSize, FontStyle.Normal))
            {
                ascender = ci.maxY;
                descender = ci.minY;
            }
            else if (_font.GetCharacterInfo('X', out ci, _fontSize, FontStyle.Normal))
            {
                ascender = ci.maxY;
                descender = ci.minY;
            }

            return new FaceInfo
            {
                Name = fontName,
                PointSize = _fontSize,
                Scale = 1f,
                CharacterCount = _characterSet.Length,
                LineHeight = _fontSize * 1.2f,
                Baseline = 0f,
                Ascender = ascender,
                CapHeight = ascender * 0.7f,
                Descender = descender,
                CenterLine = ascender * 0.5f,
                SuperscriptOffset = _fontSize * 0.3f,
                SubscriptOffset = -_fontSize * 0.2f,
                SubSize = 0.7f,
                Underline = -_fontSize * 0.1f,
                UnderlineThickness = 2f,
                TabWidth = _fontSize * 0.5f,
                Padding = 0f,
                AtlasWidth = _atlasResolution,
                AtlasHeight = _atlasResolution
            };
        }

        private void LogInfo(string msg) => _logger?.LogInfo($"[SDF] {msg}");
        private void LogError(string msg) => _logger?.LogError($"[SDF] {msg}");
        private void LogWarning(string msg) => _logger?.LogWarning($"[SDF] {msg}");

        private struct GlyphData
        {
            public char character;
            public CharacterInfo charInfo;
            public int width;
            public int height;
        }
    }
}
