using System;
using System.Collections.Generic;
using UnityEngine;

namespace TMPro
{
	// Token: 0x020002A8 RID: 680
	[ExecuteInEditMode]
	[Serializable]
	public class TMP_Settings : ScriptableObject
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x000A44AD File Offset: 0x000A26AD
		public static bool enableWordWrapping
		{
			get
			{
				return TMP_Settings.instance.m_enableWordWrapping;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06001D27 RID: 7463 RVA: 0x000A44B9 File Offset: 0x000A26B9
		public static bool enableKerning
		{
			get
			{
				return TMP_Settings.instance.m_enableKerning;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x000A44C5 File Offset: 0x000A26C5
		public static bool enableExtraPadding
		{
			get
			{
				return TMP_Settings.instance.m_enableExtraPadding;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06001D29 RID: 7465 RVA: 0x000A44D1 File Offset: 0x000A26D1
		public static bool enableTintAllSprites
		{
			get
			{
				return TMP_Settings.instance.m_enableTintAllSprites;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x000A44DD File Offset: 0x000A26DD
		public static bool enableParseEscapeCharacters
		{
			get
			{
				return TMP_Settings.instance.m_enableParseEscapeCharacters;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x000A44E9 File Offset: 0x000A26E9
		public static int missingGlyphCharacter
		{
			get
			{
				return TMP_Settings.instance.m_missingGlyphCharacter;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x000A44F5 File Offset: 0x000A26F5
		public static bool warningsDisabled
		{
			get
			{
				return TMP_Settings.instance.m_warningsDisabled;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06001D2D RID: 7469 RVA: 0x000A4501 File Offset: 0x000A2701
		public static TMP_FontAsset defaultFontAsset
		{
			get
			{
				return TMP_Settings.instance.m_defaultFontAsset;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x000A450D File Offset: 0x000A270D
		public static string defaultFontAssetPath
		{
			get
			{
				return TMP_Settings.instance.m_defaultFontAssetPath;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06001D2F RID: 7471 RVA: 0x000A4519 File Offset: 0x000A2719
		public static float defaultFontSize
		{
			get
			{
				return TMP_Settings.instance.m_defaultFontSize;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x000A4525 File Offset: 0x000A2725
		public static float defaultTextContainerWidth
		{
			get
			{
				return TMP_Settings.instance.m_defaultTextContainerWidth;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06001D31 RID: 7473 RVA: 0x000A4531 File Offset: 0x000A2731
		public static float defaultTextContainerHeight
		{
			get
			{
				return TMP_Settings.instance.m_defaultTextContainerHeight;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06001D32 RID: 7474 RVA: 0x000A453D File Offset: 0x000A273D
		public static List<TMP_FontAsset> fallbackFontAssets
		{
			get
			{
				return TMP_Settings.instance.m_fallbackFontAssets;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x000A4549 File Offset: 0x000A2749
		public static bool matchMaterialPreset
		{
			get
			{
				return TMP_Settings.instance.m_matchMaterialPreset;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x000A4555 File Offset: 0x000A2755
		public static TMP_SpriteAsset defaultSpriteAsset
		{
			get
			{
				return TMP_Settings.instance.m_defaultSpriteAsset;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x000A4561 File Offset: 0x000A2761
		public static string defaultSpriteAssetPath
		{
			get
			{
				return TMP_Settings.instance.m_defaultSpriteAssetPath;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x000A456D File Offset: 0x000A276D
		public static TMP_StyleSheet defaultStyleSheet
		{
			get
			{
				return TMP_Settings.instance.m_defaultStyleSheet;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06001D37 RID: 7479 RVA: 0x000A4579 File Offset: 0x000A2779
		public static TextAsset leadingCharacters
		{
			get
			{
				return TMP_Settings.instance.m_leadingCharacters;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06001D38 RID: 7480 RVA: 0x000A4585 File Offset: 0x000A2785
		public static TextAsset followingCharacters
		{
			get
			{
				return TMP_Settings.instance.m_followingCharacters;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06001D39 RID: 7481 RVA: 0x000A4591 File Offset: 0x000A2791
		public static TMP_Settings.LineBreakingTable linebreakingRules
		{
			get
			{
				if (TMP_Settings.instance.m_linebreakingRules == null)
				{
					TMP_Settings.LoadLinebreakingRules();
				}
				return TMP_Settings.instance.m_linebreakingRules;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x000A45AE File Offset: 0x000A27AE
		public static TMP_Settings instance
		{
			get
			{
				if (TMP_Settings.s_Instance == null)
				{
					TMP_Settings.s_Instance = Resources.Load("TMP Settings") as TMP_Settings;
				}
				return TMP_Settings.s_Instance;
			}
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x000A45D8 File Offset: 0x000A27D8
		public static TMP_Settings LoadDefaultSettings()
		{
			if (TMP_Settings.s_Instance == null)
			{
				TMP_Settings tmp_Settings = Resources.Load("TMP Settings") as TMP_Settings;
				if (tmp_Settings != null)
				{
					TMP_Settings.s_Instance = tmp_Settings;
				}
			}
			return TMP_Settings.s_Instance;
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x000A4616 File Offset: 0x000A2816
		public static TMP_Settings GetSettings()
		{
			if (TMP_Settings.instance == null)
			{
				return null;
			}
			return TMP_Settings.instance;
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x000A462C File Offset: 0x000A282C
		public static TMP_FontAsset GetFontAsset()
		{
			if (TMP_Settings.instance == null)
			{
				return null;
			}
			return TMP_Settings.instance.m_defaultFontAsset;
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x000A4647 File Offset: 0x000A2847
		public static TMP_SpriteAsset GetSpriteAsset()
		{
			if (TMP_Settings.instance == null)
			{
				return null;
			}
			return TMP_Settings.instance.m_defaultSpriteAsset;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000A4662 File Offset: 0x000A2862
		public static TMP_StyleSheet GetStyleSheet()
		{
			if (TMP_Settings.instance == null)
			{
				return null;
			}
			return TMP_Settings.instance.m_defaultStyleSheet;
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x000A4680 File Offset: 0x000A2880
		public static void LoadLinebreakingRules()
		{
			if (TMP_Settings.instance == null)
			{
				return;
			}
			if (TMP_Settings.s_Instance.m_linebreakingRules == null)
			{
				TMP_Settings.s_Instance.m_linebreakingRules = new TMP_Settings.LineBreakingTable();
			}
			TMP_Settings.s_Instance.m_linebreakingRules.leadingCharacters = TMP_Settings.GetCharacters(TMP_Settings.s_Instance.m_leadingCharacters);
			TMP_Settings.s_Instance.m_linebreakingRules.followingCharacters = TMP_Settings.GetCharacters(TMP_Settings.s_Instance.m_followingCharacters);
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x000A46F4 File Offset: 0x000A28F4
		private static Dictionary<int, char> GetCharacters(TextAsset file)
		{
			Dictionary<int, char> dictionary = new Dictionary<int, char>();
			foreach (char c in file.text)
			{
				if (!dictionary.ContainsKey((int)c))
				{
					dictionary.Add((int)c, c);
				}
			}
			return dictionary;
		}

		// Token: 0x040018DD RID: 6365
		private static TMP_Settings s_Instance;

		// Token: 0x040018DE RID: 6366
		[SerializeField]
		private bool m_enableWordWrapping;

		// Token: 0x040018DF RID: 6367
		[SerializeField]
		private bool m_enableKerning;

		// Token: 0x040018E0 RID: 6368
		[SerializeField]
		private bool m_enableExtraPadding;

		// Token: 0x040018E1 RID: 6369
		[SerializeField]
		private bool m_enableTintAllSprites;

		// Token: 0x040018E2 RID: 6370
		[SerializeField]
		private bool m_enableParseEscapeCharacters;

		// Token: 0x040018E3 RID: 6371
		[SerializeField]
		private int m_missingGlyphCharacter;

		// Token: 0x040018E4 RID: 6372
		[SerializeField]
		private bool m_warningsDisabled;

		// Token: 0x040018E5 RID: 6373
		[SerializeField]
		private TMP_FontAsset m_defaultFontAsset;

		// Token: 0x040018E6 RID: 6374
		[SerializeField]
		private string m_defaultFontAssetPath;

		// Token: 0x040018E7 RID: 6375
		[SerializeField]
		private float m_defaultFontSize;

		// Token: 0x040018E8 RID: 6376
		[SerializeField]
		private float m_defaultTextContainerWidth;

		// Token: 0x040018E9 RID: 6377
		[SerializeField]
		private float m_defaultTextContainerHeight;

		// Token: 0x040018EA RID: 6378
		[SerializeField]
		private List<TMP_FontAsset> m_fallbackFontAssets;

		// Token: 0x040018EB RID: 6379
		[SerializeField]
		private bool m_matchMaterialPreset;

		// Token: 0x040018EC RID: 6380
		[SerializeField]
		private TMP_SpriteAsset m_defaultSpriteAsset;

		// Token: 0x040018ED RID: 6381
		[SerializeField]
		private string m_defaultSpriteAssetPath;

		// Token: 0x040018EE RID: 6382
		[SerializeField]
		private TMP_StyleSheet m_defaultStyleSheet;

		// Token: 0x040018EF RID: 6383
		[SerializeField]
		private TextAsset m_leadingCharacters;

		// Token: 0x040018F0 RID: 6384
		[SerializeField]
		private TextAsset m_followingCharacters;

		// Token: 0x040018F1 RID: 6385
		[SerializeField]
		private TMP_Settings.LineBreakingTable m_linebreakingRules;

		// Token: 0x02000603 RID: 1539
		public class LineBreakingTable
		{
			// Token: 0x040023C2 RID: 9154
			public Dictionary<int, char> leadingCharacters;

			// Token: 0x040023C3 RID: 9155
			public Dictionary<int, char> followingCharacters;
		}
	}
}
