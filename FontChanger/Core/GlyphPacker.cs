using System.Collections.Generic;
using UnityEngine;
using BepInEx.Logging;

namespace FontChanger.Core
{
    public class GlyphPacker
    {
        private readonly int _atlasSize;
        private readonly ManualLogSource _logger;
        private const int Padding = 2;

        public GlyphPacker(int atlasSize, ManualLogSource logger)
        {
            _atlasSize = atlasSize;
            _logger = logger;
        }

        public struct SDFGlyphEntry
        {
            public char character;
            public CharacterInfo charInfo;
            public Texture2D sdfTexture;
        }

        public struct PackedEntry
        {
            public char character;
            public CharacterInfo charInfo;
            public int atlasX, atlasY, atlasW, atlasH;
        }

        public struct PackResult
        {
            public Texture2D atlas;
            public List<PackedEntry> entries;
        }

        public PackResult Pack(List<SDFGlyphEntry> glyphs)
        {
            glyphs.Sort((a, b) => b.sdfTexture.height.CompareTo(a.sdfTexture.height));

            var atlas = new Texture2D(_atlasSize, _atlasSize, TextureFormat.RGBA32, false);
            atlas.filterMode = FilterMode.Bilinear;
            atlas.name = "FontChanger_SDF_Atlas";

            var clearPixels = new Color[_atlasSize * _atlasSize];
            atlas.SetPixels(clearPixels);

            var entries = new List<PackedEntry>();
            int shelfX = 0, shelfY = 0, shelfHeight = 0;

            foreach (var g in glyphs)
            {
                int gw = g.sdfTexture.width;
                int gh = g.sdfTexture.height;
                if (gw <= 0 || gh <= 0) continue;
                if (gw + Padding > _atlasSize || gh + Padding > _atlasSize) continue;

                if (shelfX + gw + Padding > _atlasSize)
                {
                    shelfX = 0;
                    shelfY += shelfHeight + Padding;
                    shelfHeight = 0;
                }

                if (shelfY + gh + Padding > _atlasSize) break;

                atlas.SetPixels(shelfX, shelfY, gw, gh, g.sdfTexture.GetPixels());

                entries.Add(new PackedEntry
                {
                    character = g.character,
                    charInfo = g.charInfo,
                    atlasX = shelfX,
                    atlasY = shelfY,
                    atlasW = gw,
                    atlasH = gh
                });

                shelfX += gw + Padding;
                if (gh > shelfHeight) shelfHeight = gh;
            }

            atlas.Apply();
            atlas.hideFlags = HideFlags.HideAndDontSave;

            _logger?.LogInfo($"[Packer] {entries.Count} glyphs packed into {_atlasSize}x{_atlasSize}");

            return new PackResult { atlas = atlas, entries = entries };
        }
    }
}
