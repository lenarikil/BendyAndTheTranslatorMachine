using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000019 RID: 25
	[Serializable]
	public class BloomModel : PostProcessingModel
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00006096 File Offset: 0x00004296
		// (set) Token: 0x0600008A RID: 138 RVA: 0x0000609E File Offset: 0x0000429E
		public BloomModel.Settings settings
		{
			get
			{
				return this.m_Settings;
			}
			set
			{
				this.m_Settings = value;
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000060A7 File Offset: 0x000042A7
		public override void Reset()
		{
			this.m_Settings = BloomModel.Settings.defaultSettings;
		}

		// Token: 0x04000037 RID: 55
		[SerializeField]
		private BloomModel.Settings m_Settings = BloomModel.Settings.defaultSettings;

		// Token: 0x020000B7 RID: 183
		[Serializable]
		public struct BloomSettings
		{
			// Token: 0x17000078 RID: 120
			// (get) Token: 0x0600033D RID: 829 RVA: 0x00016514 File Offset: 0x00014714
			// (set) Token: 0x0600033C RID: 828 RVA: 0x00016506 File Offset: 0x00014706
			public float thresholdLinear
			{
				get
				{
					return Mathf.GammaToLinearSpace(this.threshold);
				}
				set
				{
					this.threshold = Mathf.LinearToGammaSpace(value);
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x0600033E RID: 830 RVA: 0x00016524 File Offset: 0x00014724
			public static BloomModel.BloomSettings defaultSettings
			{
				get
				{
					return new BloomModel.BloomSettings
					{
						intensity = 0.5f,
						threshold = 1.1f,
						softKnee = 0.5f,
						radius = 4f,
						antiFlicker = false
					};
				}
			}

			// Token: 0x040003A8 RID: 936
			[Min(0f)]
			[Tooltip("Strength of the bloom filter.")]
			public float intensity;

			// Token: 0x040003A9 RID: 937
			[Min(0f)]
			[Tooltip("Filters out pixels under this level of brightness.")]
			public float threshold;

			// Token: 0x040003AA RID: 938
			[Range(0f, 1f)]
			[Tooltip("Makes transition between under/over-threshold gradual (0 = hard threshold, 1 = soft threshold).")]
			public float softKnee;

			// Token: 0x040003AB RID: 939
			[Range(1f, 7f)]
			[Tooltip("Changes extent of veiling effects in a screen resolution-independent fashion.")]
			public float radius;

			// Token: 0x040003AC RID: 940
			[Tooltip("Reduces flashing noise with an additional filter.")]
			public bool antiFlicker;
		}

		// Token: 0x020000B8 RID: 184
		[Serializable]
		public struct LensDirtSettings
		{
			// Token: 0x1700007A RID: 122
			// (get) Token: 0x0600033F RID: 831 RVA: 0x00016574 File Offset: 0x00014774
			public static BloomModel.LensDirtSettings defaultSettings
			{
				get
				{
					return new BloomModel.LensDirtSettings
					{
						texture = null,
						intensity = 3f
					};
				}
			}

			// Token: 0x040003AD RID: 941
			[Tooltip("Dirtiness texture to add smudges or dust to the lens.")]
			public Texture texture;

			// Token: 0x040003AE RID: 942
			[Min(0f)]
			[Tooltip("Amount of lens dirtiness.")]
			public float intensity;
		}

		// Token: 0x020000B9 RID: 185
		[Serializable]
		public struct Settings
		{
			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000340 RID: 832 RVA: 0x000165A0 File Offset: 0x000147A0
			public static BloomModel.Settings defaultSettings
			{
				get
				{
					return new BloomModel.Settings
					{
						bloom = BloomModel.BloomSettings.defaultSettings,
						lensDirt = BloomModel.LensDirtSettings.defaultSettings
					};
				}
			}

			// Token: 0x040003AF RID: 943
			public BloomModel.BloomSettings bloom;

			// Token: 0x040003B0 RID: 944
			public BloomModel.LensDirtSettings lensDirt;
		}
	}
}
