using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public class DepthOfFieldModel : PostProcessingModel
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000061D4 File Offset: 0x000043D4
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x000061DC File Offset: 0x000043DC
		public DepthOfFieldModel.Settings settings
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

		// Token: 0x060000A2 RID: 162 RVA: 0x000061E5 File Offset: 0x000043E5
		public override void Reset()
		{
			this.m_Settings = DepthOfFieldModel.Settings.defaultSettings;
		}

		// Token: 0x0400003D RID: 61
		[SerializeField]
		private DepthOfFieldModel.Settings m_Settings = DepthOfFieldModel.Settings.defaultSettings;

		// Token: 0x020000C9 RID: 201
		public enum KernelSize
		{
			// Token: 0x040003FC RID: 1020
			Small,
			// Token: 0x040003FD RID: 1021
			Medium,
			// Token: 0x040003FE RID: 1022
			Large,
			// Token: 0x040003FF RID: 1023
			VeryLarge
		}

		// Token: 0x020000CA RID: 202
		[Serializable]
		public struct Settings
		{
			// Token: 0x17000088 RID: 136
			// (get) Token: 0x0600034D RID: 845 RVA: 0x00016B78 File Offset: 0x00014D78
			public static DepthOfFieldModel.Settings defaultSettings
			{
				get
				{
					return new DepthOfFieldModel.Settings
					{
						focusDistance = 10f,
						aperture = 5.6f,
						focalLength = 50f,
						useCameraFov = false,
						kernelSize = DepthOfFieldModel.KernelSize.Medium
					};
				}
			}

			// Token: 0x04000400 RID: 1024
			[Min(0.1f)]
			[Tooltip("Distance to the point of focus.")]
			public float focusDistance;

			// Token: 0x04000401 RID: 1025
			[Range(0.05f, 32f)]
			[Tooltip("Ratio of aperture (known as f-stop or f-number). The smaller the value is, the shallower the depth of field is.")]
			public float aperture;

			// Token: 0x04000402 RID: 1026
			[Range(1f, 300f)]
			[Tooltip("Distance between the lens and the film. The larger the value is, the shallower the depth of field is.")]
			public float focalLength;

			// Token: 0x04000403 RID: 1027
			[Tooltip("Calculate the focal length automatically from the field-of-view value set on the camera. Using this setting isn't recommended.")]
			public bool useCameraFov;

			// Token: 0x04000404 RID: 1028
			[Tooltip("Convolution kernel size of the bokeh filter, which determines the maximum radius of bokeh. It also affects the performance (the larger the kernel is, the longer the GPU time is required).")]
			public DepthOfFieldModel.KernelSize kernelSize;
		}
	}
}
