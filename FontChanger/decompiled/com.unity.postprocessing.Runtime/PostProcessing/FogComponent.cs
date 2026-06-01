using System;
using UnityEngine.Rendering;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200000F RID: 15
	public sealed class FogComponent : PostProcessingComponentCommandBuffer<FogModel>
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00004799 File Offset: 0x00002999
		public override bool active
		{
			get
			{
				return base.model.enabled && this.context.isGBufferAvailable && RenderSettings.fog && !this.context.interrupted;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000047CC File Offset: 0x000029CC
		public override string GetName()
		{
			return "Fog";
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000047D3 File Offset: 0x000029D3
		public override DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.Depth;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000047D6 File Offset: 0x000029D6
		public override CameraEvent GetCameraEvent()
		{
			return CameraEvent.AfterImageEffectsOpaque;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000047DC File Offset: 0x000029DC
		public override void PopulateCommandBuffer(CommandBuffer cb)
		{
			FogModel.Settings settings = base.model.settings;
			Material material = this.context.materialFactory.Get("Hidden/Post FX/Fog");
			material.shaderKeywords = null;
			Color color = (GraphicsUtils.isLinearColorSpace ? RenderSettings.fogColor.linear : RenderSettings.fogColor);
			material.SetColor(FogComponent.Uniforms._FogColor, color);
			material.SetFloat(FogComponent.Uniforms._Density, RenderSettings.fogDensity);
			material.SetFloat(FogComponent.Uniforms._Start, RenderSettings.fogStartDistance);
			material.SetFloat(FogComponent.Uniforms._End, RenderSettings.fogEndDistance);
			switch (RenderSettings.fogMode)
			{
			case FogMode.Linear:
				material.EnableKeyword("FOG_LINEAR");
				break;
			case FogMode.Exponential:
				material.EnableKeyword("FOG_EXP");
				break;
			case FogMode.ExponentialSquared:
				material.EnableKeyword("FOG_EXP2");
				break;
			}
			RenderTextureFormat renderTextureFormat = (this.context.isHdr ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.Default);
			cb.GetTemporaryRT(FogComponent.Uniforms._TempRT, this.context.width, this.context.height, 24, FilterMode.Bilinear, renderTextureFormat);
			cb.Blit(BuiltinRenderTextureType.CameraTarget, FogComponent.Uniforms._TempRT);
			cb.Blit(FogComponent.Uniforms._TempRT, BuiltinRenderTextureType.CameraTarget, material, settings.excludeSkybox ? 1 : 0);
			cb.ReleaseTemporaryRT(FogComponent.Uniforms._TempRT);
		}

		// Token: 0x04000024 RID: 36
		private const string k_ShaderString = "Hidden/Post FX/Fog";

		// Token: 0x020000A2 RID: 162
		private static class Uniforms
		{
			// Token: 0x04000314 RID: 788
			internal static readonly int _FogColor = Shader.PropertyToID("_FogColor");

			// Token: 0x04000315 RID: 789
			internal static readonly int _Density = Shader.PropertyToID("_Density");

			// Token: 0x04000316 RID: 790
			internal static readonly int _Start = Shader.PropertyToID("_Start");

			// Token: 0x04000317 RID: 791
			internal static readonly int _End = Shader.PropertyToID("_End");

			// Token: 0x04000318 RID: 792
			internal static readonly int _TempRT = Shader.PropertyToID("_TempRT");
		}
	}
}
