using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class MotionBlurModel : PostProcessingModel
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000062C9 File Offset: 0x000044C9
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x000062D1 File Offset: 0x000044D1
		public MotionBlurModel.Settings settings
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

		// Token: 0x060000B6 RID: 182 RVA: 0x000062DA File Offset: 0x000044DA
		public override void Reset()
		{
			this.m_Settings = MotionBlurModel.Settings.defaultSettings;
		}

		// Token: 0x04000042 RID: 66
		[SerializeField]
		private MotionBlurModel.Settings m_Settings = MotionBlurModel.Settings.defaultSettings;

		// Token: 0x020000D0 RID: 208
		[Serializable]
		public struct Settings
		{
			// Token: 0x1700008D RID: 141
			// (get) Token: 0x06000352 RID: 850 RVA: 0x00016CCC File Offset: 0x00014ECC
			public static MotionBlurModel.Settings defaultSettings
			{
				get
				{
					return new MotionBlurModel.Settings
					{
						shutterAngle = 270f,
						sampleCount = 10,
						frameBlending = 0f
					};
				}
			}

			// Token: 0x04000418 RID: 1048
			[Range(0f, 360f)]
			[Tooltip("The angle of rotary shutter. Larger values give longer exposure.")]
			public float shutterAngle;

			// Token: 0x04000419 RID: 1049
			[Range(4f, 32f)]
			[Tooltip("The amount of sample points, which affects quality and performances.")]
			public int sampleCount;

			// Token: 0x0400041A RID: 1050
			[Range(0f, 1f)]
			[Tooltip("The strength of multiple frame blending. The opacity of preceding frames are determined from this coefficient and time differences.")]
			public float frameBlending;
		}
	}
}
