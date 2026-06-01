using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200001E RID: 30
	[Serializable]
	public class DitheringModel : PostProcessingModel
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00006205 File Offset: 0x00004405
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x0000620D File Offset: 0x0000440D
		public DitheringModel.Settings settings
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

		// Token: 0x060000A6 RID: 166 RVA: 0x00006216 File Offset: 0x00004416
		public override void Reset()
		{
			this.m_Settings = DitheringModel.Settings.defaultSettings;
		}

		// Token: 0x0400003E RID: 62
		[SerializeField]
		private DitheringModel.Settings m_Settings = DitheringModel.Settings.defaultSettings;

		// Token: 0x020000CB RID: 203
		[Serializable]
		public struct Settings
		{
			// Token: 0x17000089 RID: 137
			// (get) Token: 0x0600034E RID: 846 RVA: 0x00016BC4 File Offset: 0x00014DC4
			public static DitheringModel.Settings defaultSettings
			{
				get
				{
					return default(DitheringModel.Settings);
				}
			}
		}
	}
}
