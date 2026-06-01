using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public class BuiltinDebugViewsModel : PostProcessingModel
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000060C7 File Offset: 0x000042C7
		// (set) Token: 0x0600008E RID: 142 RVA: 0x000060CF File Offset: 0x000042CF
		public BuiltinDebugViewsModel.Settings settings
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000060D8 File Offset: 0x000042D8
		public bool willInterrupt
		{
			get
			{
				return !this.IsModeActive(BuiltinDebugViewsModel.Mode.None) && !this.IsModeActive(BuiltinDebugViewsModel.Mode.EyeAdaptation) && !this.IsModeActive(BuiltinDebugViewsModel.Mode.PreGradingLog) && !this.IsModeActive(BuiltinDebugViewsModel.Mode.LogLut) && !this.IsModeActive(BuiltinDebugViewsModel.Mode.UserLut);
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000610B File Offset: 0x0000430B
		public override void Reset()
		{
			this.settings = BuiltinDebugViewsModel.Settings.defaultSettings;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00006118 File Offset: 0x00004318
		public bool IsModeActive(BuiltinDebugViewsModel.Mode mode)
		{
			return this.m_Settings.mode == mode;
		}

		// Token: 0x04000038 RID: 56
		[SerializeField]
		private BuiltinDebugViewsModel.Settings m_Settings = BuiltinDebugViewsModel.Settings.defaultSettings;

		// Token: 0x020000BA RID: 186
		[Serializable]
		public struct DepthSettings
		{
			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000341 RID: 833 RVA: 0x000165D0 File Offset: 0x000147D0
			public static BuiltinDebugViewsModel.DepthSettings defaultSettings
			{
				get
				{
					return new BuiltinDebugViewsModel.DepthSettings
					{
						scale = 1f
					};
				}
			}

			// Token: 0x040003B1 RID: 945
			[Range(0f, 1f)]
			[Tooltip("Scales the camera far plane before displaying the depth map.")]
			public float scale;
		}

		// Token: 0x020000BB RID: 187
		[Serializable]
		public struct MotionVectorsSettings
		{
			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000342 RID: 834 RVA: 0x000165F4 File Offset: 0x000147F4
			public static BuiltinDebugViewsModel.MotionVectorsSettings defaultSettings
			{
				get
				{
					return new BuiltinDebugViewsModel.MotionVectorsSettings
					{
						sourceOpacity = 1f,
						motionImageOpacity = 0f,
						motionImageAmplitude = 16f,
						motionVectorsOpacity = 1f,
						motionVectorsResolution = 24,
						motionVectorsAmplitude = 64f
					};
				}
			}

			// Token: 0x040003B2 RID: 946
			[Range(0f, 1f)]
			[Tooltip("Opacity of the source render.")]
			public float sourceOpacity;

			// Token: 0x040003B3 RID: 947
			[Range(0f, 1f)]
			[Tooltip("Opacity of the per-pixel motion vector colors.")]
			public float motionImageOpacity;

			// Token: 0x040003B4 RID: 948
			[Min(0f)]
			[Tooltip("Because motion vectors are mainly very small vectors, you can use this setting to make them more visible.")]
			public float motionImageAmplitude;

			// Token: 0x040003B5 RID: 949
			[Range(0f, 1f)]
			[Tooltip("Opacity for the motion vector arrows.")]
			public float motionVectorsOpacity;

			// Token: 0x040003B6 RID: 950
			[Range(8f, 64f)]
			[Tooltip("The arrow density on screen.")]
			public int motionVectorsResolution;

			// Token: 0x040003B7 RID: 951
			[Min(0f)]
			[Tooltip("Tweaks the arrows length.")]
			public float motionVectorsAmplitude;
		}

		// Token: 0x020000BC RID: 188
		public enum Mode
		{
			// Token: 0x040003B9 RID: 953
			None,
			// Token: 0x040003BA RID: 954
			Depth,
			// Token: 0x040003BB RID: 955
			Normals,
			// Token: 0x040003BC RID: 956
			MotionVectors,
			// Token: 0x040003BD RID: 957
			AmbientOcclusion,
			// Token: 0x040003BE RID: 958
			EyeAdaptation,
			// Token: 0x040003BF RID: 959
			FocusPlane,
			// Token: 0x040003C0 RID: 960
			PreGradingLog,
			// Token: 0x040003C1 RID: 961
			LogLut,
			// Token: 0x040003C2 RID: 962
			UserLut
		}

		// Token: 0x020000BD RID: 189
		[Serializable]
		public struct Settings
		{
			// Token: 0x1700007E RID: 126
			// (get) Token: 0x06000343 RID: 835 RVA: 0x00016650 File Offset: 0x00014850
			public static BuiltinDebugViewsModel.Settings defaultSettings
			{
				get
				{
					return new BuiltinDebugViewsModel.Settings
					{
						mode = BuiltinDebugViewsModel.Mode.None,
						depth = BuiltinDebugViewsModel.DepthSettings.defaultSettings,
						motionVectors = BuiltinDebugViewsModel.MotionVectorsSettings.defaultSettings
					};
				}
			}

			// Token: 0x040003C3 RID: 963
			public BuiltinDebugViewsModel.Mode mode;

			// Token: 0x040003C4 RID: 964
			public BuiltinDebugViewsModel.DepthSettings depth;

			// Token: 0x040003C5 RID: 965
			public BuiltinDebugViewsModel.MotionVectorsSettings motionVectors;
		}
	}
}
