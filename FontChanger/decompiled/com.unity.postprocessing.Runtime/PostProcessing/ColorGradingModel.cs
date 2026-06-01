using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public class ColorGradingModel : PostProcessingModel
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000616C File Offset: 0x0000436C
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00006174 File Offset: 0x00004374
		public ColorGradingModel.Settings settings
		{
			get
			{
				return this.m_Settings;
			}
			set
			{
				this.m_Settings = value;
				this.OnValidate();
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00006183 File Offset: 0x00004383
		// (set) Token: 0x0600009A RID: 154 RVA: 0x0000618B File Offset: 0x0000438B
		public bool isDirty { get; internal set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00006194 File Offset: 0x00004394
		// (set) Token: 0x0600009C RID: 156 RVA: 0x0000619C File Offset: 0x0000439C
		public RenderTexture bakedLut { get; internal set; }

		// Token: 0x0600009D RID: 157 RVA: 0x000061A5 File Offset: 0x000043A5
		public override void Reset()
		{
			this.m_Settings = ColorGradingModel.Settings.defaultSettings;
			this.OnValidate();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000061B8 File Offset: 0x000043B8
		public override void OnValidate()
		{
			this.isDirty = true;
		}

		// Token: 0x0400003A RID: 58
		[SerializeField]
		private ColorGradingModel.Settings m_Settings = ColorGradingModel.Settings.defaultSettings;

		// Token: 0x020000BF RID: 191
		public enum Tonemapper
		{
			// Token: 0x040003C9 RID: 969
			None,
			// Token: 0x040003CA RID: 970
			ACES,
			// Token: 0x040003CB RID: 971
			Neutral
		}

		// Token: 0x020000C0 RID: 192
		[Serializable]
		public struct TonemappingSettings
		{
			// Token: 0x17000080 RID: 128
			// (get) Token: 0x06000345 RID: 837 RVA: 0x000166B4 File Offset: 0x000148B4
			public static ColorGradingModel.TonemappingSettings defaultSettings
			{
				get
				{
					return new ColorGradingModel.TonemappingSettings
					{
						tonemapper = ColorGradingModel.Tonemapper.Neutral,
						neutralBlackIn = 0.02f,
						neutralWhiteIn = 10f,
						neutralBlackOut = 0f,
						neutralWhiteOut = 10f,
						neutralWhiteLevel = 5.3f,
						neutralWhiteClip = 10f
					};
				}
			}

			// Token: 0x040003CC RID: 972
			[Tooltip("Tonemapping algorithm to use at the end of the color grading process. Use \"Neutral\" if you need a customizable tonemapper or \"Filmic\" to give a standard filmic look to your scenes.")]
			public ColorGradingModel.Tonemapper tonemapper;

			// Token: 0x040003CD RID: 973
			[Range(-0.1f, 0.1f)]
			public float neutralBlackIn;

			// Token: 0x040003CE RID: 974
			[Range(1f, 20f)]
			public float neutralWhiteIn;

			// Token: 0x040003CF RID: 975
			[Range(-0.09f, 0.1f)]
			public float neutralBlackOut;

			// Token: 0x040003D0 RID: 976
			[Range(1f, 19f)]
			public float neutralWhiteOut;

			// Token: 0x040003D1 RID: 977
			[Range(0.1f, 20f)]
			public float neutralWhiteLevel;

			// Token: 0x040003D2 RID: 978
			[Range(1f, 10f)]
			public float neutralWhiteClip;
		}

		// Token: 0x020000C1 RID: 193
		[Serializable]
		public struct BasicSettings
		{
			// Token: 0x17000081 RID: 129
			// (get) Token: 0x06000346 RID: 838 RVA: 0x0001671C File Offset: 0x0001491C
			public static ColorGradingModel.BasicSettings defaultSettings
			{
				get
				{
					return new ColorGradingModel.BasicSettings
					{
						postExposure = 0f,
						temperature = 0f,
						tint = 0f,
						hueShift = 0f,
						saturation = 1f,
						contrast = 1f
					};
				}
			}

			// Token: 0x040003D3 RID: 979
			[Tooltip("Adjusts the overall exposure of the scene in EV units. This is applied after HDR effect and right before tonemapping so it won't affect previous effects in the chain.")]
			public float postExposure;

			// Token: 0x040003D4 RID: 980
			[Range(-100f, 100f)]
			[Tooltip("Sets the white balance to a custom color temperature.")]
			public float temperature;

			// Token: 0x040003D5 RID: 981
			[Range(-100f, 100f)]
			[Tooltip("Sets the white balance to compensate for a green or magenta tint.")]
			public float tint;

			// Token: 0x040003D6 RID: 982
			[Range(-180f, 180f)]
			[Tooltip("Shift the hue of all colors.")]
			public float hueShift;

			// Token: 0x040003D7 RID: 983
			[Range(0f, 2f)]
			[Tooltip("Pushes the intensity of all colors.")]
			public float saturation;

			// Token: 0x040003D8 RID: 984
			[Range(0f, 2f)]
			[Tooltip("Expands or shrinks the overall range of tonal values.")]
			public float contrast;
		}

		// Token: 0x020000C2 RID: 194
		[Serializable]
		public struct ChannelMixerSettings
		{
			// Token: 0x17000082 RID: 130
			// (get) Token: 0x06000347 RID: 839 RVA: 0x0001677C File Offset: 0x0001497C
			public static ColorGradingModel.ChannelMixerSettings defaultSettings
			{
				get
				{
					return new ColorGradingModel.ChannelMixerSettings
					{
						red = new Vector3(1f, 0f, 0f),
						green = new Vector3(0f, 1f, 0f),
						blue = new Vector3(0f, 0f, 1f),
						currentEditingChannel = 0
					};
				}
			}

			// Token: 0x040003D9 RID: 985
			public Vector3 red;

			// Token: 0x040003DA RID: 986
			public Vector3 green;

			// Token: 0x040003DB RID: 987
			public Vector3 blue;

			// Token: 0x040003DC RID: 988
			[HideInInspector]
			public int currentEditingChannel;
		}

		// Token: 0x020000C3 RID: 195
		[Serializable]
		public struct LogWheelsSettings
		{
			// Token: 0x17000083 RID: 131
			// (get) Token: 0x06000348 RID: 840 RVA: 0x000167EC File Offset: 0x000149EC
			public static ColorGradingModel.LogWheelsSettings defaultSettings
			{
				get
				{
					return new ColorGradingModel.LogWheelsSettings
					{
						slope = Color.clear,
						power = Color.clear,
						offset = Color.clear
					};
				}
			}

			// Token: 0x040003DD RID: 989
			[Trackball("GetSlopeValue")]
			public Color slope;

			// Token: 0x040003DE RID: 990
			[Trackball("GetPowerValue")]
			public Color power;

			// Token: 0x040003DF RID: 991
			[Trackball("GetOffsetValue")]
			public Color offset;
		}

		// Token: 0x020000C4 RID: 196
		[Serializable]
		public struct LinearWheelsSettings
		{
			// Token: 0x17000084 RID: 132
			// (get) Token: 0x06000349 RID: 841 RVA: 0x00016828 File Offset: 0x00014A28
			public static ColorGradingModel.LinearWheelsSettings defaultSettings
			{
				get
				{
					return new ColorGradingModel.LinearWheelsSettings
					{
						lift = Color.clear,
						gamma = Color.clear,
						gain = Color.clear
					};
				}
			}

			// Token: 0x040003E0 RID: 992
			[Trackball("GetLiftValue")]
			public Color lift;

			// Token: 0x040003E1 RID: 993
			[Trackball("GetGammaValue")]
			public Color gamma;

			// Token: 0x040003E2 RID: 994
			[Trackball("GetGainValue")]
			public Color gain;
		}

		// Token: 0x020000C5 RID: 197
		public enum ColorWheelMode
		{
			// Token: 0x040003E4 RID: 996
			Linear,
			// Token: 0x040003E5 RID: 997
			Log
		}

		// Token: 0x020000C6 RID: 198
		[Serializable]
		public struct ColorWheelsSettings
		{
			// Token: 0x17000085 RID: 133
			// (get) Token: 0x0600034A RID: 842 RVA: 0x00016864 File Offset: 0x00014A64
			public static ColorGradingModel.ColorWheelsSettings defaultSettings
			{
				get
				{
					return new ColorGradingModel.ColorWheelsSettings
					{
						mode = ColorGradingModel.ColorWheelMode.Log,
						log = ColorGradingModel.LogWheelsSettings.defaultSettings,
						linear = ColorGradingModel.LinearWheelsSettings.defaultSettings
					};
				}
			}

			// Token: 0x040003E6 RID: 998
			public ColorGradingModel.ColorWheelMode mode;

			// Token: 0x040003E7 RID: 999
			[TrackballGroup]
			public ColorGradingModel.LogWheelsSettings log;

			// Token: 0x040003E8 RID: 1000
			[TrackballGroup]
			public ColorGradingModel.LinearWheelsSettings linear;
		}

		// Token: 0x020000C7 RID: 199
		[Serializable]
		public struct CurvesSettings
		{
			// Token: 0x17000086 RID: 134
			// (get) Token: 0x0600034B RID: 843 RVA: 0x0001689C File Offset: 0x00014A9C
			public static ColorGradingModel.CurvesSettings defaultSettings
			{
				get
				{
					return new ColorGradingModel.CurvesSettings
					{
						master = new ColorGradingCurve(new AnimationCurve(new Keyframe[]
						{
							new Keyframe(0f, 0f, 1f, 1f),
							new Keyframe(1f, 1f, 1f, 1f)
						}), 0f, false, new Vector2(0f, 1f)),
						red = new ColorGradingCurve(new AnimationCurve(new Keyframe[]
						{
							new Keyframe(0f, 0f, 1f, 1f),
							new Keyframe(1f, 1f, 1f, 1f)
						}), 0f, false, new Vector2(0f, 1f)),
						green = new ColorGradingCurve(new AnimationCurve(new Keyframe[]
						{
							new Keyframe(0f, 0f, 1f, 1f),
							new Keyframe(1f, 1f, 1f, 1f)
						}), 0f, false, new Vector2(0f, 1f)),
						blue = new ColorGradingCurve(new AnimationCurve(new Keyframe[]
						{
							new Keyframe(0f, 0f, 1f, 1f),
							new Keyframe(1f, 1f, 1f, 1f)
						}), 0f, false, new Vector2(0f, 1f)),
						hueVShue = new ColorGradingCurve(new AnimationCurve(), 0.5f, true, new Vector2(0f, 1f)),
						hueVSsat = new ColorGradingCurve(new AnimationCurve(), 0.5f, true, new Vector2(0f, 1f)),
						satVSsat = new ColorGradingCurve(new AnimationCurve(), 0.5f, false, new Vector2(0f, 1f)),
						lumVSsat = new ColorGradingCurve(new AnimationCurve(), 0.5f, false, new Vector2(0f, 1f)),
						e_CurrentEditingCurve = 0,
						e_CurveY = true,
						e_CurveR = false,
						e_CurveG = false,
						e_CurveB = false
					};
				}
			}

			// Token: 0x040003E9 RID: 1001
			public ColorGradingCurve master;

			// Token: 0x040003EA RID: 1002
			public ColorGradingCurve red;

			// Token: 0x040003EB RID: 1003
			public ColorGradingCurve green;

			// Token: 0x040003EC RID: 1004
			public ColorGradingCurve blue;

			// Token: 0x040003ED RID: 1005
			public ColorGradingCurve hueVShue;

			// Token: 0x040003EE RID: 1006
			public ColorGradingCurve hueVSsat;

			// Token: 0x040003EF RID: 1007
			public ColorGradingCurve satVSsat;

			// Token: 0x040003F0 RID: 1008
			public ColorGradingCurve lumVSsat;

			// Token: 0x040003F1 RID: 1009
			[HideInInspector]
			public int e_CurrentEditingCurve;

			// Token: 0x040003F2 RID: 1010
			[HideInInspector]
			public bool e_CurveY;

			// Token: 0x040003F3 RID: 1011
			[HideInInspector]
			public bool e_CurveR;

			// Token: 0x040003F4 RID: 1012
			[HideInInspector]
			public bool e_CurveG;

			// Token: 0x040003F5 RID: 1013
			[HideInInspector]
			public bool e_CurveB;
		}

		// Token: 0x020000C8 RID: 200
		[Serializable]
		public struct Settings
		{
			// Token: 0x17000087 RID: 135
			// (get) Token: 0x0600034C RID: 844 RVA: 0x00016B24 File Offset: 0x00014D24
			public static ColorGradingModel.Settings defaultSettings
			{
				get
				{
					return new ColorGradingModel.Settings
					{
						tonemapping = ColorGradingModel.TonemappingSettings.defaultSettings,
						basic = ColorGradingModel.BasicSettings.defaultSettings,
						channelMixer = ColorGradingModel.ChannelMixerSettings.defaultSettings,
						colorWheels = ColorGradingModel.ColorWheelsSettings.defaultSettings,
						curves = ColorGradingModel.CurvesSettings.defaultSettings
					};
				}
			}

			// Token: 0x040003F6 RID: 1014
			public ColorGradingModel.TonemappingSettings tonemapping;

			// Token: 0x040003F7 RID: 1015
			public ColorGradingModel.BasicSettings basic;

			// Token: 0x040003F8 RID: 1016
			public ColorGradingModel.ChannelMixerSettings channelMixer;

			// Token: 0x040003F9 RID: 1017
			public ColorGradingModel.ColorWheelsSettings colorWheels;

			// Token: 0x040003FA RID: 1018
			public ColorGradingModel.CurvesSettings curves;
		}
	}
}
