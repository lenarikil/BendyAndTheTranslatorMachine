using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000020 RID: 32
	[Serializable]
	public class FogModel : PostProcessingModel
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00006267 File Offset: 0x00004467
		// (set) Token: 0x060000AD RID: 173 RVA: 0x0000626F File Offset: 0x0000446F
		public FogModel.Settings settings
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

		// Token: 0x060000AE RID: 174 RVA: 0x00006278 File Offset: 0x00004478
		public override void Reset()
		{
			this.m_Settings = FogModel.Settings.defaultSettings;
		}

		// Token: 0x04000040 RID: 64
		[SerializeField]
		private FogModel.Settings m_Settings = FogModel.Settings.defaultSettings;

		// Token: 0x020000CE RID: 206
		[Serializable]
		public struct Settings
		{
			// Token: 0x1700008B RID: 139
			// (get) Token: 0x06000350 RID: 848 RVA: 0x00016C68 File Offset: 0x00014E68
			public static FogModel.Settings defaultSettings
			{
				get
				{
					return new FogModel.Settings
					{
						excludeSkybox = true
					};
				}
			}

			// Token: 0x04000413 RID: 1043
			[Tooltip("Should the fog affect the skybox?")]
			public bool excludeSkybox;
		}
	}
}
