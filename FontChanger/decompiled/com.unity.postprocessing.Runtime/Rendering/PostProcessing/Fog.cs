using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000051 RID: 81
	[Serializable]
	public sealed class Fog
	{
		// Token: 0x0600014F RID: 335 RVA: 0x0000AA71 File Offset: 0x00008C71
		internal DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.Depth;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000AA74 File Offset: 0x00008C74
		internal bool IsEnabledAndSupported(PostProcessRenderContext context)
		{
			return this.enabled && RenderSettings.fog && !RuntimeUtilities.scriptableRenderPipelineActive && context.resources.shaders.deferredFog && context.resources.shaders.deferredFog.isSupported && context.camera.actualRenderingPath == RenderingPath.DeferredShading;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000AAD8 File Offset: 0x00008CD8
		internal void Render(PostProcessRenderContext context)
		{
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.deferredFog);
			propertySheet.ClearKeywords();
			Color color = (RuntimeUtilities.isLinearColorSpace ? RenderSettings.fogColor.linear : RenderSettings.fogColor);
			propertySheet.properties.SetVector(ShaderIDs.FogColor, color);
			propertySheet.properties.SetVector(ShaderIDs.FogParams, new Vector3(RenderSettings.fogDensity, RenderSettings.fogStartDistance, RenderSettings.fogEndDistance));
			context.command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, this.excludeSkybox ? 1 : 0, false);
		}

		// Token: 0x04000108 RID: 264
		[Tooltip("Enables the internal deferred fog pass. Actual fog settings should be set in the Lighting panel.")]
		public bool enabled = true;

		// Token: 0x04000109 RID: 265
		[Tooltip("Should the fog affect the skybox?")]
		public bool excludeSkybox = true;
	}
}
