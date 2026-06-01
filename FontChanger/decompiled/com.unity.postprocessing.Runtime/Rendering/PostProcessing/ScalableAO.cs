using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000059 RID: 89
	[Serializable]
	public sealed class ScalableAO : IAmbientOcclusionMethod
	{
		// Token: 0x06000179 RID: 377 RVA: 0x0000C4C4 File Offset: 0x0000A6C4
		public ScalableAO(AmbientOcclusion settings)
		{
			this.m_Settings = settings;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000C51C File Offset: 0x0000A71C
		public DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.Depth | DepthTextureMode.DepthNormals;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000C520 File Offset: 0x0000A720
		private void DoLazyInitialization(PostProcessRenderContext context)
		{
			this.m_PropertySheet = context.propertySheets.Get(context.resources.shaders.scalableAO);
			bool flag = false;
			if (this.m_Result == null || !this.m_Result.IsCreated())
			{
				this.m_Result = context.GetScreenSpaceTemporaryRT(0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear, 0, 0);
				this.m_Result.hideFlags = HideFlags.DontSave;
				this.m_Result.filterMode = FilterMode.Bilinear;
				flag = true;
			}
			else if (this.m_Result.width != context.width || this.m_Result.height != context.height)
			{
				this.m_Result.Release();
				this.m_Result.width = context.width;
				this.m_Result.height = context.height;
				flag = true;
			}
			if (flag)
			{
				this.m_Result.Create();
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000C600 File Offset: 0x0000A800
		private void Render(PostProcessRenderContext context, CommandBuffer cmd, int occlusionSource)
		{
			this.DoLazyInitialization(context);
			this.m_Settings.radius.value = Mathf.Max(this.m_Settings.radius.value, 0.0001f);
			bool flag = this.m_Settings.quality.value < AmbientOcclusionQuality.High;
			float value = this.m_Settings.intensity.value;
			float value2 = this.m_Settings.radius.value;
			float num = (flag ? 0.5f : 1f);
			float num2 = (float)this.m_SampleCount[(int)this.m_Settings.quality.value];
			PropertySheet propertySheet = this.m_PropertySheet;
			propertySheet.ClearKeywords();
			propertySheet.properties.SetVector(ShaderIDs.AOParams, new Vector4(value, value2, num, num2));
			propertySheet.properties.SetVector(ShaderIDs.AOColor, Color.white - this.m_Settings.color.value);
			if (context.camera.actualRenderingPath == RenderingPath.Forward && RenderSettings.fog)
			{
				propertySheet.EnableKeyword("APPLY_FORWARD_FOG");
				propertySheet.properties.SetVector(ShaderIDs.FogParams, new Vector3(RenderSettings.fogDensity, RenderSettings.fogStartDistance, RenderSettings.fogEndDistance));
			}
			int num3 = (flag ? 2 : 1);
			int occlusionTexture = ShaderIDs.OcclusionTexture1;
			int num4 = context.width / num3;
			int num5 = context.height / num3;
			context.GetScreenSpaceTemporaryRT(cmd, occlusionTexture, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear, FilterMode.Bilinear, num4, num5);
			cmd.BlitFullscreenTriangle(BuiltinRenderTextureType.None, occlusionTexture, propertySheet, occlusionSource, false);
			int occlusionTexture2 = ShaderIDs.OcclusionTexture2;
			context.GetScreenSpaceTemporaryRT(cmd, occlusionTexture2, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear, FilterMode.Bilinear, 0, 0);
			cmd.BlitFullscreenTriangle(occlusionTexture, occlusionTexture2, propertySheet, 2 + occlusionSource, false);
			cmd.ReleaseTemporaryRT(occlusionTexture);
			cmd.BlitFullscreenTriangle(occlusionTexture2, this.m_Result, propertySheet, 4, false);
			cmd.ReleaseTemporaryRT(occlusionTexture2);
			if (context.IsDebugOverlayEnabled(DebugOverlay.AmbientOcclusion))
			{
				context.PushDebugOverlay(cmd, this.m_Result, propertySheet, 7);
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000C808 File Offset: 0x0000AA08
		public void RenderAfterOpaque(PostProcessRenderContext context)
		{
			CommandBuffer command = context.command;
			command.BeginSample("Ambient Occlusion");
			this.Render(context, command, 0);
			command.SetGlobalTexture(ShaderIDs.SAOcclusionTexture, this.m_Result);
			command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, BuiltinRenderTextureType.CameraTarget, this.m_PropertySheet, 5, false);
			command.EndSample("Ambient Occlusion");
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000C86C File Offset: 0x0000AA6C
		public void RenderAmbientOnly(PostProcessRenderContext context)
		{
			CommandBuffer command = context.command;
			command.BeginSample("Ambient Occlusion Render");
			this.Render(context, command, 1);
			command.EndSample("Ambient Occlusion Render");
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000C8A0 File Offset: 0x0000AAA0
		public void CompositeAmbientOnly(PostProcessRenderContext context)
		{
			CommandBuffer command = context.command;
			command.BeginSample("Ambient Occlusion Composite");
			command.SetGlobalTexture(ShaderIDs.SAOcclusionTexture, this.m_Result);
			command.BlitFullscreenTriangle(BuiltinRenderTextureType.None, this.m_MRT, BuiltinRenderTextureType.CameraTarget, this.m_PropertySheet, 6, false);
			command.EndSample("Ambient Occlusion Composite");
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000C8FE File Offset: 0x0000AAFE
		public void Release()
		{
			RuntimeUtilities.Destroy(this.m_Result);
			this.m_Result = null;
		}

		// Token: 0x04000123 RID: 291
		private RenderTexture m_Result;

		// Token: 0x04000124 RID: 292
		private PropertySheet m_PropertySheet;

		// Token: 0x04000125 RID: 293
		private AmbientOcclusion m_Settings;

		// Token: 0x04000126 RID: 294
		private readonly RenderTargetIdentifier[] m_MRT = new RenderTargetIdentifier[]
		{
			BuiltinRenderTextureType.GBuffer0,
			BuiltinRenderTextureType.CameraTarget
		};

		// Token: 0x04000127 RID: 295
		private readonly int[] m_SampleCount = new int[] { 4, 6, 10, 8, 12 };

		// Token: 0x020000E1 RID: 225
		private enum Pass
		{
			// Token: 0x0400046F RID: 1135
			OcclusionEstimationForward,
			// Token: 0x04000470 RID: 1136
			OcclusionEstimationDeferred,
			// Token: 0x04000471 RID: 1137
			HorizontalBlurForward,
			// Token: 0x04000472 RID: 1138
			HorizontalBlurDeferred,
			// Token: 0x04000473 RID: 1139
			VerticalBlur,
			// Token: 0x04000474 RID: 1140
			CompositionForward,
			// Token: 0x04000475 RID: 1141
			CompositionDeferred,
			// Token: 0x04000476 RID: 1142
			DebugOverlay
		}
	}
}
