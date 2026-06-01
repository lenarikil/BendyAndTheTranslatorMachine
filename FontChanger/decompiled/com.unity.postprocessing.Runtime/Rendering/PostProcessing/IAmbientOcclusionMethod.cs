using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200003B RID: 59
	public interface IAmbientOcclusionMethod
	{
		// Token: 0x06000113 RID: 275
		DepthTextureMode GetCameraFlags();

		// Token: 0x06000114 RID: 276
		void RenderAfterOpaque(PostProcessRenderContext context);

		// Token: 0x06000115 RID: 277
		void RenderAmbientOnly(PostProcessRenderContext context);

		// Token: 0x06000116 RID: 278
		void CompositeAmbientOnly(PostProcessRenderContext context);

		// Token: 0x06000117 RID: 279
		void Release();
	}
}
