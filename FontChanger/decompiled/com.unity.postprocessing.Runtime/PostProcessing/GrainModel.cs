using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class GrainModel : PostProcessingModel
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00006298 File Offset: 0x00004498
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000062A0 File Offset: 0x000044A0
		public GrainModel.Settings settings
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

		// Token: 0x060000B2 RID: 178 RVA: 0x000062A9 File Offset: 0x000044A9
		public override void Reset()
		{
			this.m_Settings = GrainModel.Settings.defaultSettings;
		}

		// Token: 0x04000041 RID: 65
		[SerializeField]
		private GrainModel.Settings m_Settings = GrainModel.Settings.defaultSettings;

		// Token: 0x020000CF RID: 207
		[Serializable]
		public struct Settings
		{
			// Token: 0x1700008C RID: 140
			// (get) Token: 0x06000351 RID: 849 RVA: 0x00016C88 File Offset: 0x00014E88
			public static GrainModel.Settings defaultSettings
			{
				get
				{
					return new GrainModel.Settings
					{
						colored = true,
						intensity = 0.5f,
						size = 1f,
						luminanceContribution = 0.8f
					};
				}
			}

			// Token: 0x04000414 RID: 1044
			[Tooltip("Enable the use of colored grain.")]
			public bool colored;

			// Token: 0x04000415 RID: 1045
			[Range(0f, 1f)]
			[Tooltip("Grain strength. Higher means more visible grain.")]
			public float intensity;

			// Token: 0x04000416 RID: 1046
			[Range(0.3f, 3f)]
			[Tooltip("Grain particle size.")]
			public float size;

			// Token: 0x04000417 RID: 1047
			[Range(0f, 1f)]
			[Tooltip("Controls the noisiness response curve based on scene luminance. Lower values mean less noise in dark areas.")]
			public float luminanceContribution;
		}
	}
}
