using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200001B RID: 27
	[Serializable]
	public class ChromaticAberrationModel : PostProcessingModel
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000613B File Offset: 0x0000433B
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00006143 File Offset: 0x00004343
		public ChromaticAberrationModel.Settings settings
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

		// Token: 0x06000095 RID: 149 RVA: 0x0000614C File Offset: 0x0000434C
		public override void Reset()
		{
			this.m_Settings = ChromaticAberrationModel.Settings.defaultSettings;
		}

		// Token: 0x04000039 RID: 57
		[SerializeField]
		private ChromaticAberrationModel.Settings m_Settings = ChromaticAberrationModel.Settings.defaultSettings;

		// Token: 0x020000BE RID: 190
		[Serializable]
		public struct Settings
		{
			// Token: 0x1700007F RID: 127
			// (get) Token: 0x06000344 RID: 836 RVA: 0x00016688 File Offset: 0x00014888
			public static ChromaticAberrationModel.Settings defaultSettings
			{
				get
				{
					return new ChromaticAberrationModel.Settings
					{
						spectralTexture = null,
						intensity = 0.1f
					};
				}
			}

			// Token: 0x040003C6 RID: 966
			[Tooltip("Shift the hue of chromatic aberrations.")]
			public Texture2D spectralTexture;

			// Token: 0x040003C7 RID: 967
			[Range(0f, 1f)]
			[Tooltip("Amount of tangential distortion.")]
			public float intensity;
		}
	}
}
