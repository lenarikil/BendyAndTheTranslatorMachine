using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000042 RID: 66
	public sealed class BloomRenderer : PostProcessEffectRenderer<Bloom>
	{
		// Token: 0x0600012A RID: 298 RVA: 0x0000820C File Offset: 0x0000640C
		public override void Init()
		{
			this.m_Pyramid = new BloomRenderer.Level[16];
			for (int i = 0; i < 16; i++)
			{
				this.m_Pyramid[i] = new BloomRenderer.Level
				{
					down = Shader.PropertyToID("_BloomMipDown" + i.ToString()),
					up = Shader.PropertyToID("_BloomMipUp" + i.ToString())
				};
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00008284 File Offset: 0x00006484
		public override void Render(PostProcessRenderContext context)
		{
			CommandBuffer command = context.command;
			command.BeginSample("BloomPyramid");
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.bloom);
			propertySheet.properties.SetTexture(ShaderIDs.AutoExposureTex, context.autoExposureTexture);
			float num = Mathf.Clamp(base.settings.anamorphicRatio, -1f, 1f);
			float num2 = ((num < 0f) ? (-num) : 0f);
			float num3 = ((num > 0f) ? num : 0f);
			int num4 = Mathf.FloorToInt((float)context.screenWidth / (2f - num2));
			int num5 = Mathf.FloorToInt((float)context.screenHeight / (2f - num3));
			float num6 = Mathf.Log((float)Mathf.Max(num4, num5), 2f) + Mathf.Min(base.settings.diffusion.value, 10f) - 10f;
			int num7 = Mathf.FloorToInt(num6);
			int num8 = Mathf.Clamp(num7, 1, 16);
			float num9 = 0.5f + num6 - (float)num7;
			propertySheet.properties.SetFloat(ShaderIDs.SampleScale, num9);
			float num10 = Mathf.GammaToLinearSpace(base.settings.threshold.value);
			float num11 = num10 * base.settings.softKnee.value + 1E-05f;
			Vector4 vector = new Vector4(num10, num10 - num11, num11 * 2f, 0.25f / num11);
			propertySheet.properties.SetVector(ShaderIDs.Threshold, vector);
			float num12 = Mathf.GammaToLinearSpace(base.settings.clamp.value);
			propertySheet.properties.SetVector(ShaderIDs.Params, new Vector4(num12, 0f, 0f, 0f));
			int num13 = (base.settings.fastMode ? 1 : 0);
			RenderTargetIdentifier renderTargetIdentifier = context.source;
			for (int i = 0; i < num8; i++)
			{
				int down = this.m_Pyramid[i].down;
				int up = this.m_Pyramid[i].up;
				int num14 = ((i == 0) ? num13 : (2 + num13));
				context.GetScreenSpaceTemporaryRT(command, down, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, num4, num5);
				context.GetScreenSpaceTemporaryRT(command, up, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, num4, num5);
				command.BlitFullscreenTriangle(renderTargetIdentifier, down, propertySheet, num14, false);
				renderTargetIdentifier = down;
				num4 = Mathf.Max(num4 / 2, 1);
				num5 = Mathf.Max(num5 / 2, 1);
			}
			int num15 = this.m_Pyramid[num8 - 1].down;
			for (int j = num8 - 2; j >= 0; j--)
			{
				int down2 = this.m_Pyramid[j].down;
				int up2 = this.m_Pyramid[j].up;
				command.SetGlobalTexture(ShaderIDs.BloomTex, down2);
				command.BlitFullscreenTriangle(num15, up2, propertySheet, 4 + num13, false);
				num15 = up2;
			}
			Color linear = base.settings.color.value.linear;
			float num16 = RuntimeUtilities.Exp2(base.settings.intensity.value / 10f) - 1f;
			Vector4 vector2 = new Vector4(num9, num16, base.settings.dirtIntensity.value, (float)num8);
			if (context.IsDebugOverlayEnabled(DebugOverlay.BloomThreshold))
			{
				context.PushDebugOverlay(command, context.source, propertySheet, 6);
			}
			else if (context.IsDebugOverlayEnabled(DebugOverlay.BloomBuffer))
			{
				propertySheet.properties.SetVector(ShaderIDs.ColorIntensity, new Vector4(linear.r, linear.g, linear.b, num16));
				context.PushDebugOverlay(command, this.m_Pyramid[0].up, propertySheet, 7 + num13);
			}
			Texture texture = ((base.settings.dirtTexture.value == null) ? RuntimeUtilities.blackTexture : base.settings.dirtTexture.value);
			float num17 = (float)texture.width / (float)texture.height;
			float num18 = (float)context.screenWidth / (float)context.screenHeight;
			Vector4 vector3 = new Vector4(1f, 1f, 0f, 0f);
			if (num17 > num18)
			{
				vector3.x = num18 / num17;
				vector3.z = (1f - vector3.x) * 0.5f;
			}
			else if (num18 > num17)
			{
				vector3.y = num17 / num18;
				vector3.w = (1f - vector3.y) * 0.5f;
			}
			PropertySheet uberSheet = context.uberSheet;
			if (base.settings.fastMode)
			{
				uberSheet.EnableKeyword("BLOOM_LOW");
			}
			else
			{
				uberSheet.EnableKeyword("BLOOM");
			}
			uberSheet.properties.SetVector(ShaderIDs.Bloom_DirtTileOffset, vector3);
			uberSheet.properties.SetVector(ShaderIDs.Bloom_Settings, vector2);
			uberSheet.properties.SetColor(ShaderIDs.Bloom_Color, linear);
			uberSheet.properties.SetTexture(ShaderIDs.Bloom_DirtTex, texture);
			command.SetGlobalTexture(ShaderIDs.BloomTex, num15);
			for (int k = 0; k < num8; k++)
			{
				if (this.m_Pyramid[k].down != num15)
				{
					command.ReleaseTemporaryRT(this.m_Pyramid[k].down);
				}
				if (this.m_Pyramid[k].up != num15)
				{
					command.ReleaseTemporaryRT(this.m_Pyramid[k].up);
				}
			}
			command.EndSample("BloomPyramid");
			context.bloomBufferNameID = num15;
		}

		// Token: 0x040000BA RID: 186
		private BloomRenderer.Level[] m_Pyramid;

		// Token: 0x040000BB RID: 187
		private const int k_MaxPyramidSize = 16;

		// Token: 0x020000DA RID: 218
		private enum Pass
		{
			// Token: 0x04000440 RID: 1088
			Prefilter13,
			// Token: 0x04000441 RID: 1089
			Prefilter4,
			// Token: 0x04000442 RID: 1090
			Downsample13,
			// Token: 0x04000443 RID: 1091
			Downsample4,
			// Token: 0x04000444 RID: 1092
			UpsampleTent,
			// Token: 0x04000445 RID: 1093
			UpsampleBox,
			// Token: 0x04000446 RID: 1094
			DebugOverlayThreshold,
			// Token: 0x04000447 RID: 1095
			DebugOverlayTent,
			// Token: 0x04000448 RID: 1096
			DebugOverlayBox
		}

		// Token: 0x020000DB RID: 219
		private struct Level
		{
			// Token: 0x04000449 RID: 1097
			internal int down;

			// Token: 0x0400044A RID: 1098
			internal int up;
		}
	}
}
