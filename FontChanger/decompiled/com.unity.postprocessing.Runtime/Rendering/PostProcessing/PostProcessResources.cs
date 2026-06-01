using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000086 RID: 134
	public sealed class PostProcessResources : ScriptableObject
	{
		// Token: 0x040001F6 RID: 502
		public Texture2D[] blueNoise64;

		// Token: 0x040001F7 RID: 503
		public Texture2D[] blueNoise256;

		// Token: 0x040001F8 RID: 504
		public PostProcessResources.SMAALuts smaaLuts;

		// Token: 0x040001F9 RID: 505
		public PostProcessResources.Shaders shaders;

		// Token: 0x040001FA RID: 506
		public PostProcessResources.ComputeShaders computeShaders;

		// Token: 0x020000F3 RID: 243
		[Serializable]
		public sealed class Shaders
		{
			// Token: 0x0600036F RID: 879 RVA: 0x00017059 File Offset: 0x00015259
			public PostProcessResources.Shaders Clone()
			{
				return (PostProcessResources.Shaders)base.MemberwiseClone();
			}

			// Token: 0x040004A8 RID: 1192
			public Shader bloom;

			// Token: 0x040004A9 RID: 1193
			public Shader copy;

			// Token: 0x040004AA RID: 1194
			public Shader copyStd;

			// Token: 0x040004AB RID: 1195
			public Shader discardAlpha;

			// Token: 0x040004AC RID: 1196
			public Shader depthOfField;

			// Token: 0x040004AD RID: 1197
			public Shader finalPass;

			// Token: 0x040004AE RID: 1198
			public Shader grainBaker;

			// Token: 0x040004AF RID: 1199
			public Shader motionBlur;

			// Token: 0x040004B0 RID: 1200
			public Shader temporalAntialiasing;

			// Token: 0x040004B1 RID: 1201
			public Shader subpixelMorphologicalAntialiasing;

			// Token: 0x040004B2 RID: 1202
			public Shader texture2dLerp;

			// Token: 0x040004B3 RID: 1203
			public Shader uber;

			// Token: 0x040004B4 RID: 1204
			public Shader lut2DBaker;

			// Token: 0x040004B5 RID: 1205
			public Shader lightMeter;

			// Token: 0x040004B6 RID: 1206
			public Shader gammaHistogram;

			// Token: 0x040004B7 RID: 1207
			public Shader waveform;

			// Token: 0x040004B8 RID: 1208
			public Shader vectorscope;

			// Token: 0x040004B9 RID: 1209
			public Shader debugOverlays;

			// Token: 0x040004BA RID: 1210
			public Shader deferredFog;

			// Token: 0x040004BB RID: 1211
			public Shader scalableAO;

			// Token: 0x040004BC RID: 1212
			public Shader multiScaleAO;

			// Token: 0x040004BD RID: 1213
			public Shader screenSpaceReflections;
		}

		// Token: 0x020000F4 RID: 244
		[Serializable]
		public sealed class ComputeShaders
		{
			// Token: 0x06000371 RID: 881 RVA: 0x0001706E File Offset: 0x0001526E
			public PostProcessResources.ComputeShaders Clone()
			{
				return (PostProcessResources.ComputeShaders)base.MemberwiseClone();
			}

			// Token: 0x040004BE RID: 1214
			public ComputeShader autoExposure;

			// Token: 0x040004BF RID: 1215
			public ComputeShader exposureHistogram;

			// Token: 0x040004C0 RID: 1216
			public ComputeShader lut3DBaker;

			// Token: 0x040004C1 RID: 1217
			public ComputeShader texture3dLerp;

			// Token: 0x040004C2 RID: 1218
			public ComputeShader gammaHistogram;

			// Token: 0x040004C3 RID: 1219
			public ComputeShader waveform;

			// Token: 0x040004C4 RID: 1220
			public ComputeShader vectorscope;

			// Token: 0x040004C5 RID: 1221
			public ComputeShader multiScaleAODownsample1;

			// Token: 0x040004C6 RID: 1222
			public ComputeShader multiScaleAODownsample2;

			// Token: 0x040004C7 RID: 1223
			public ComputeShader multiScaleAORender;

			// Token: 0x040004C8 RID: 1224
			public ComputeShader multiScaleAOUpsample;

			// Token: 0x040004C9 RID: 1225
			public ComputeShader gaussianDownsample;
		}

		// Token: 0x020000F5 RID: 245
		[Serializable]
		public sealed class SMAALuts
		{
			// Token: 0x040004CA RID: 1226
			public Texture2D area;

			// Token: 0x040004CB RID: 1227
			public Texture2D search;
		}
	}
}
