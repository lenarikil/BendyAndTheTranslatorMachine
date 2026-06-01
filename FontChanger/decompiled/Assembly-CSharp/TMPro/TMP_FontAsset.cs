using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200029F RID: 671
	[Serializable]
	public class TMP_FontAsset : TMP_Asset
	{
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06001C58 RID: 7256 RVA: 0x0009ED9C File Offset: 0x0009CF9C
		public static TMP_FontAsset defaultFontAsset
		{
			get
			{
				if (TMP_FontAsset.s_defaultFontAsset == null)
				{
					TMP_FontAsset.s_defaultFontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/ARIAL SDF");
				}
				return TMP_FontAsset.s_defaultFontAsset;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06001C59 RID: 7257 RVA: 0x0009EDBF File Offset: 0x0009CFBF
		public FaceInfo fontInfo
		{
			get
			{
				return this.m_fontInfo;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x0009EDC7 File Offset: 0x0009CFC7
		public Dictionary<int, TMP_Glyph> characterDictionary
		{
			get
			{
				if (this.m_characterDictionary == null)
				{
					this.ReadFontDefinition();
				}
				return this.m_characterDictionary;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06001C5B RID: 7259 RVA: 0x0009EDDD File Offset: 0x0009CFDD
		public Dictionary<int, KerningPair> kerningDictionary
		{
			get
			{
				return this.m_kerningDictionary;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x0009EDE5 File Offset: 0x0009CFE5
		public KerningTable kerningInfo
		{
			get
			{
				return this.m_kerningInfo;
			}
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x0009EDED File Offset: 0x0009CFED
		private void OnEnable()
		{
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x0009EDEF File Offset: 0x0009CFEF
		private void OnDisable()
		{
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x0009EDF1 File Offset: 0x0009CFF1
		public void AddFaceInfo(FaceInfo faceInfo)
		{
			this.m_fontInfo = faceInfo;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x0009EDFC File Offset: 0x0009CFFC
		public void AddGlyphInfo(TMP_Glyph[] glyphInfo)
		{
			this.m_glyphInfoList = new List<TMP_Glyph>();
			int num = glyphInfo.Length;
			this.m_fontInfo.CharacterCount = num;
			this.m_characterSet = new int[num];
			for (int i = 0; i < num; i++)
			{
				TMP_Glyph tmp_Glyph = new TMP_Glyph();
				tmp_Glyph.id = glyphInfo[i].id;
				tmp_Glyph.x = glyphInfo[i].x;
				tmp_Glyph.y = glyphInfo[i].y;
				tmp_Glyph.width = glyphInfo[i].width;
				tmp_Glyph.height = glyphInfo[i].height;
				tmp_Glyph.xOffset = glyphInfo[i].xOffset;
				tmp_Glyph.yOffset = glyphInfo[i].yOffset;
				tmp_Glyph.xAdvance = glyphInfo[i].xAdvance;
				tmp_Glyph.scale = 1f;
				this.m_glyphInfoList.Add(tmp_Glyph);
				this.m_characterSet[i] = tmp_Glyph.id;
			}
			this.m_glyphInfoList = this.m_glyphInfoList.OrderBy<TMP_Glyph, int>((TMP_Glyph s) => s.id).ToList<TMP_Glyph>();
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x0009EF12 File Offset: 0x0009D112
		public void AddKerningInfo(KerningTable kerningTable)
		{
			this.m_kerningInfo = kerningTable;
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x0009EF1C File Offset: 0x0009D11C
		public void ReadFontDefinition()
		{
			if (this.m_fontInfo == null)
			{
				return;
			}
			this.m_characterDictionary = new Dictionary<int, TMP_Glyph>();
			for (int i = 0; i < this.m_glyphInfoList.Count; i++)
			{
				TMP_Glyph tmp_Glyph = this.m_glyphInfoList[i];
				if (!this.m_characterDictionary.ContainsKey(tmp_Glyph.id))
				{
					this.m_characterDictionary.Add(tmp_Glyph.id, tmp_Glyph);
				}
				if (tmp_Glyph.scale == 0f)
				{
					tmp_Glyph.scale = 1f;
				}
			}
			TMP_Glyph tmp_Glyph2 = new TMP_Glyph();
			if (this.m_characterDictionary.ContainsKey(32))
			{
				this.m_characterDictionary[32].width = this.m_characterDictionary[32].xAdvance;
				this.m_characterDictionary[32].height = this.m_fontInfo.Ascender - this.m_fontInfo.Descender;
				this.m_characterDictionary[32].yOffset = this.m_fontInfo.Ascender;
				this.m_characterDictionary[32].scale = 1f;
			}
			else
			{
				tmp_Glyph2 = new TMP_Glyph();
				tmp_Glyph2.id = 32;
				tmp_Glyph2.x = 0f;
				tmp_Glyph2.y = 0f;
				tmp_Glyph2.width = this.m_fontInfo.Ascender / 5f;
				tmp_Glyph2.height = this.m_fontInfo.Ascender - this.m_fontInfo.Descender;
				tmp_Glyph2.xOffset = 0f;
				tmp_Glyph2.yOffset = this.m_fontInfo.Ascender;
				tmp_Glyph2.xAdvance = this.m_fontInfo.PointSize / 4f;
				tmp_Glyph2.scale = 1f;
				this.m_characterDictionary.Add(32, tmp_Glyph2);
			}
			if (!this.m_characterDictionary.ContainsKey(160))
			{
				tmp_Glyph2 = TMP_Glyph.Clone(this.m_characterDictionary[32]);
				this.m_characterDictionary.Add(160, tmp_Glyph2);
			}
			if (!this.m_characterDictionary.ContainsKey(8203))
			{
				tmp_Glyph2 = TMP_Glyph.Clone(this.m_characterDictionary[32]);
				tmp_Glyph2.width = 0f;
				tmp_Glyph2.xAdvance = 0f;
				this.m_characterDictionary.Add(8203, tmp_Glyph2);
			}
			if (!this.m_characterDictionary.ContainsKey(8288))
			{
				tmp_Glyph2 = TMP_Glyph.Clone(this.m_characterDictionary[32]);
				tmp_Glyph2.width = 0f;
				tmp_Glyph2.xAdvance = 0f;
				this.m_characterDictionary.Add(8288, tmp_Glyph2);
			}
			if (!this.m_characterDictionary.ContainsKey(10))
			{
				tmp_Glyph2 = new TMP_Glyph();
				tmp_Glyph2.id = 10;
				tmp_Glyph2.x = 0f;
				tmp_Glyph2.y = 0f;
				tmp_Glyph2.width = 10f;
				tmp_Glyph2.height = this.m_characterDictionary[32].height;
				tmp_Glyph2.xOffset = 0f;
				tmp_Glyph2.yOffset = this.m_characterDictionary[32].yOffset;
				tmp_Glyph2.xAdvance = 0f;
				tmp_Glyph2.scale = 1f;
				this.m_characterDictionary.Add(10, tmp_Glyph2);
				if (!this.m_characterDictionary.ContainsKey(13))
				{
					this.m_characterDictionary.Add(13, tmp_Glyph2);
				}
			}
			if (!this.m_characterDictionary.ContainsKey(9))
			{
				tmp_Glyph2 = new TMP_Glyph();
				tmp_Glyph2.id = 9;
				tmp_Glyph2.x = this.m_characterDictionary[32].x;
				tmp_Glyph2.y = this.m_characterDictionary[32].y;
				tmp_Glyph2.width = this.m_characterDictionary[32].width * (float)this.tabSize + (this.m_characterDictionary[32].xAdvance - this.m_characterDictionary[32].width) * (float)(this.tabSize - 1);
				tmp_Glyph2.height = this.m_characterDictionary[32].height;
				tmp_Glyph2.xOffset = this.m_characterDictionary[32].xOffset;
				tmp_Glyph2.yOffset = this.m_characterDictionary[32].yOffset;
				tmp_Glyph2.xAdvance = this.m_characterDictionary[32].xAdvance * (float)this.tabSize;
				tmp_Glyph2.scale = 1f;
				this.m_characterDictionary.Add(9, tmp_Glyph2);
			}
			this.m_fontInfo.TabWidth = this.m_characterDictionary[9].xAdvance;
			if (this.m_fontInfo.CapHeight == 0f && this.m_characterDictionary.ContainsKey(65))
			{
				this.m_fontInfo.CapHeight = this.m_characterDictionary[65].yOffset;
			}
			if (this.m_fontInfo.Scale == 0f)
			{
				this.m_fontInfo.Scale = 1f;
			}
			this.m_kerningDictionary = new Dictionary<int, KerningPair>();
			List<KerningPair> kerningPairs = this.m_kerningInfo.kerningPairs;
			for (int j = 0; j < kerningPairs.Count; j++)
			{
				KerningPair kerningPair = kerningPairs[j];
				KerningPairKey kerningPairKey = new KerningPairKey(kerningPair.AscII_Left, kerningPair.AscII_Right);
				if (!this.m_kerningDictionary.ContainsKey(kerningPairKey.key))
				{
					this.m_kerningDictionary.Add(kerningPairKey.key, kerningPair);
				}
				else if (!TMP_Settings.warningsDisabled)
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						"Kerning Key for [",
						kerningPairKey.ascii_Left.ToString(),
						"] and [",
						kerningPairKey.ascii_Right.ToString(),
						"] already exists."
					}));
				}
			}
			this.hashCode = TMP_TextUtilities.GetSimpleHashCode(base.name);
			this.materialHashCode = TMP_TextUtilities.GetSimpleHashCode(this.material.name);
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x0009F4F7 File Offset: 0x0009D6F7
		public bool HasCharacter(int character)
		{
			return this.m_characterDictionary != null && this.m_characterDictionary.ContainsKey(character);
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x0009F514 File Offset: 0x0009D714
		public bool HasCharacter(char character)
		{
			return this.m_characterDictionary != null && this.m_characterDictionary.ContainsKey((int)character);
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x0009F534 File Offset: 0x0009D734
		public bool HasCharacter(char character, bool searchFallbacks)
		{
			if (this.m_characterDictionary == null)
			{
				return false;
			}
			if (this.m_characterDictionary.ContainsKey((int)character))
			{
				return true;
			}
			if (searchFallbacks)
			{
				if (this.fallbackFontAssets != null && this.fallbackFontAssets.Count > 0)
				{
					for (int i = 0; i < this.fallbackFontAssets.Count; i++)
					{
						if (this.fallbackFontAssets[i].characterDictionary != null && this.fallbackFontAssets[i].characterDictionary.ContainsKey((int)character))
						{
							return true;
						}
					}
				}
				if (TMP_Settings.fallbackFontAssets != null && TMP_Settings.fallbackFontAssets.Count > 0)
				{
					for (int j = 0; j < TMP_Settings.fallbackFontAssets.Count; j++)
					{
						if (TMP_Settings.fallbackFontAssets[j].characterDictionary != null && TMP_Settings.fallbackFontAssets[j].characterDictionary.ContainsKey((int)character))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x0009F614 File Offset: 0x0009D814
		public bool HasCharacters(string text, out List<char> missingCharacters)
		{
			if (this.m_characterDictionary == null)
			{
				missingCharacters = null;
				return false;
			}
			missingCharacters = new List<char>();
			for (int i = 0; i < text.Length; i++)
			{
				if (!this.m_characterDictionary.ContainsKey((int)text[i]))
				{
					missingCharacters.Add(text[i]);
				}
			}
			return missingCharacters.Count == 0;
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x0009F674 File Offset: 0x0009D874
		public static string GetCharacters(TMP_FontAsset fontAsset)
		{
			string text = string.Empty;
			for (int i = 0; i < fontAsset.m_glyphInfoList.Count; i++)
			{
				text += ((char)fontAsset.m_glyphInfoList[i].id).ToString();
			}
			return text;
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x0009F6C0 File Offset: 0x0009D8C0
		public static int[] GetCharactersArray(TMP_FontAsset fontAsset)
		{
			int[] array = new int[fontAsset.m_glyphInfoList.Count];
			for (int i = 0; i < fontAsset.m_glyphInfoList.Count; i++)
			{
				array[i] = fontAsset.m_glyphInfoList[i].id;
			}
			return array;
		}

		// Token: 0x04001866 RID: 6246
		private static TMP_FontAsset s_defaultFontAsset;

		// Token: 0x04001867 RID: 6247
		public TMP_FontAsset.FontAssetTypes fontAssetType;

		// Token: 0x04001868 RID: 6248
		[SerializeField]
		private FaceInfo m_fontInfo;

		// Token: 0x04001869 RID: 6249
		[SerializeField]
		public Texture2D atlas;

		// Token: 0x0400186A RID: 6250
		[SerializeField]
		private List<TMP_Glyph> m_glyphInfoList;

		// Token: 0x0400186B RID: 6251
		private Dictionary<int, TMP_Glyph> m_characterDictionary;

		// Token: 0x0400186C RID: 6252
		private Dictionary<int, KerningPair> m_kerningDictionary;

		// Token: 0x0400186D RID: 6253
		[SerializeField]
		private KerningTable m_kerningInfo;

		// Token: 0x0400186E RID: 6254
		[SerializeField]
		private KerningPair m_kerningPair;

		// Token: 0x0400186F RID: 6255
		[SerializeField]
		public List<TMP_FontAsset> fallbackFontAssets;

		// Token: 0x04001870 RID: 6256
		[SerializeField]
		public FontCreationSetting fontCreationSettings;

		// Token: 0x04001871 RID: 6257
		[SerializeField]
		public TMP_FontWeights[] fontWeights = new TMP_FontWeights[10];

		// Token: 0x04001872 RID: 6258
		private int[] m_characterSet;

		// Token: 0x04001873 RID: 6259
		public float normalStyle;

		// Token: 0x04001874 RID: 6260
		public float normalSpacingOffset;

		// Token: 0x04001875 RID: 6261
		public float boldStyle = 0.75f;

		// Token: 0x04001876 RID: 6262
		public float boldSpacing = 7f;

		// Token: 0x04001877 RID: 6263
		public byte italicStyle = 35;

		// Token: 0x04001878 RID: 6264
		public byte tabSize = 10;

		// Token: 0x04001879 RID: 6265
		private byte m_oldTabSize;

		// Token: 0x020005F0 RID: 1520
		public enum FontAssetTypes
		{
			// Token: 0x0400238C RID: 9100
			None,
			// Token: 0x0400238D RID: 9101
			SDF,
			// Token: 0x0400238E RID: 9102
			Bitmap
		}
	}
}
