using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200004E RID: 78
	public sealed class DepthOfFieldRenderer : PostProcessEffectRenderer<DepthOfField>
	{
		// Token: 0x06000145 RID: 325 RVA: 0x0000A4A4 File Offset: 0x000086A4
		public DepthOfFieldRenderer()
		{
			for (int i = 0; i < 2; i++)
			{
				this.m_CoCHistoryTextures[i] = new RenderTexture[2];
				this.m_HistoryPingPong[i] = 0;
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000A4F2 File Offset: 0x000086F2
		public override DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.Depth;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000A4F5 File Offset: 0x000086F5
		private RenderTextureFormat SelectFormat(RenderTextureFormat primary, RenderTextureFormat secondary)
		{
			if (primary.IsSupported())
			{
				return primary;
			}
			if (secondary.IsSupported())
			{
				return secondary;
			}
			return RenderTextureFormat.Default;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000A50C File Offset: 0x0000870C
		private float CalculateMaxCoCRadius(int screenHeight)
		{
			float num = (float)base.settings.kernelSize.value * 4f + 6f;
			return Mathf.Min(0.05f, num / (float)screenHeight);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000A548 File Offset: 0x00008748
		private RenderTexture CheckHistory(int eye, int id, PostProcessRenderContext context, RenderTextureFormat format)
		{
			RenderTexture renderTexture = this.m_CoCHistoryTextures[eye][id];
			if (this.m_ResetHistory || renderTexture == null || !renderTexture.IsCreated() || renderTexture.width != context.width || renderTexture.height != context.height)
			{
				RenderTexture.ReleaseTemporary(renderTexture);
				renderTexture = context.GetScreenSpaceTemporaryRT(0, format, RenderTextureReadWrite.Default, 0, 0);
				renderTexture.name = "CoC History, Eye: " + eye.ToString() + ", ID: " + id.ToString();
				renderTexture.filterMode = FilterMode.Bilinear;
				renderTexture.Create();
				this.m_CoCHistoryTextures[eye][id] = renderTexture;
			}
			return renderTexture;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000A5E8 File Offset: 0x000087E8
		public override void Render(PostProcessRenderContext context)
		{
			RenderTextureFormat renderTextureFormat = RenderTextureFormat.DefaultHDR;
			RenderTextureFormat renderTextureFormat2 = this.SelectFormat(RenderTextureFormat.R8, RenderTextureFormat.RHalf);
			float num = 0.024f * ((float)context.height / 1080f);
			float num2 = base.settings.focalLength.value / 1000f;
			float num3 = Mathf.Max(base.settings.focusDistance.value, num2);
			float num4 = (float)context.screenWidth / (float)context.screenHeight;
			float num5 = num2 * num2 / (base.settings.aperture.value * (num3 - num2) * num * 2f);
			float num6 = this.CalculateMaxCoCRadius(context.screenHeight);
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.depthOfField);
			propertySheet.properties.Clear();
			propertySheet.properties.SetFloat(ShaderIDs.Distance, num3);
			propertySheet.properties.SetFloat(ShaderIDs.LensCoeff, num5);
			propertySheet.properties.SetFloat(ShaderIDs.MaxCoC, num6);
			propertySheet.properties.SetFloat(ShaderIDs.RcpMaxCoC, 1f / num6);
			propertySheet.properties.SetFloat(ShaderIDs.RcpAspect, 1f / num4);
			CommandBuffer command = context.command;
			command.BeginSample("DepthOfField");
			context.GetScreenSpaceTemporaryRT(command, ShaderIDs.CoCTex, 0, renderTextureFormat2, RenderTextureReadWrite.Linear, FilterMode.Bilinear, 0, 0);
			command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, ShaderIDs.CoCTex, propertySheet, 0, false);
			if (context.IsTemporalAntialiasingActive())
			{
				float motionBlending = context.temporalAntialiasing.motionBlending;
				float num7 = (this.m_ResetHistory ? 0f : motionBlending);
				Vector2 jitter = context.temporalAntialiasing.jitter;
				propertySheet.properties.SetVector(ShaderIDs.TaaParams, new Vector3(jitter.x, jitter.y, num7));
				int num8 = this.m_HistoryPingPong[context.xrActiveEye];
				RenderTexture renderTexture = this.CheckHistory(context.xrActiveEye, ++num8 % 2, context, renderTextureFormat2);
				RenderTexture renderTexture2 = this.CheckHistory(context.xrActiveEye, ++num8 % 2, context, renderTextureFormat2);
				this.m_HistoryPingPong[context.xrActiveEye] = (num8 + 1) % 2;
				command.BlitFullscreenTriangle(renderTexture, renderTexture2, propertySheet, 1, false);
				command.ReleaseTemporaryRT(ShaderIDs.CoCTex);
				command.SetGlobalTexture(ShaderIDs.CoCTex, renderTexture2);
			}
			context.GetScreenSpaceTemporaryRT(command, ShaderIDs.DepthOfFieldTex, 0, renderTextureFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, context.width / 2, context.height / 2);
			command.BlitFullscreenTriangle(context.source, ShaderIDs.DepthOfFieldTex, propertySheet, 2, false);
			context.GetScreenSpaceTemporaryRT(command, ShaderIDs.DepthOfFieldTemp, 0, renderTextureFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, context.width / 2, context.height / 2);
			command.BlitFullscreenTriangle(ShaderIDs.DepthOfFieldTex, ShaderIDs.DepthOfFieldTemp, propertySheet, (int)(3 + base.settings.kernelSize.value), false);
			command.BlitFullscreenTriangle(ShaderIDs.DepthOfFieldTemp, ShaderIDs.DepthOfFieldTex, propertySheet, 7, false);
			command.ReleaseTemporaryRT(ShaderIDs.DepthOfFieldTemp);
			if (context.IsDebugOverlayEnabled(DebugOverlay.DepthOfField))
			{
				context.PushDebugOverlay(command, context.source, propertySheet, 9);
			}
			command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 8, false);
			command.ReleaseTemporaryRT(ShaderIDs.DepthOfFieldTex);
			if (!context.IsTemporalAntialiasingActive())
			{
				command.ReleaseTemporaryRT(ShaderIDs.CoCTex);
			}
			command.EndSample("DepthOfField");
			this.m_ResetHistory = false;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000A970 File Offset: 0x00008B70
		public override void Release()
		{
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < this.m_CoCHistoryTextures[i].Length; j++)
				{
					RenderTexture.ReleaseTemporary(this.m_CoCHistoryTextures[i][j]);
					this.m_CoCHistoryTextures[i][j] = null;
				}
				this.m_HistoryPingPong[i] = 0;
			}
			this.ResetHistory();
		}

		// Token: 0x04000100 RID: 256
		private const int k_NumEyes = 2;

		// Token: 0x04000101 RID: 257
		private const int k_NumCoCHistoryTextures = 2;

		// Token: 0x04000102 RID: 258
		private readonly RenderTexture[][] m_CoCHistoryTextures = new RenderTexture[2][];

		// Token: 0x04000103 RID: 259
		private int[] m_HistoryPingPong = new int[2];

		// Token: 0x04000104 RID: 260
		private const float k_FilmHeight = 0.024f;

		// Token: 0x020000DD RID: 221
		private enum Pass
		{
			// Token: 0x04000450 RID: 1104
			CoCCalculation,
			// Token: 0x04000451 RID: 1105
			CoCTemporalFilter,
			// Token: 0x04000452 RID: 1106
			DownsampleAndPrefilter,
			// Token: 0x04000453 RID: 1107
			BokehSmallKernel,
			// Token: 0x04000454 RID: 1108
			BokehMediumKernel,
			// Token: 0x04000455 RID: 1109
			BokehLargeKernel,
			// Token: 0x04000456 RID: 1110
			BokehVeryLargeKernel,
			// Token: 0x04000457 RID: 1111
			PostFilter,
			// Token: 0x04000458 RID: 1112
			Combine,
			// Token: 0x04000459 RID: 1113
			DebugOverlay
		}
	}
}
