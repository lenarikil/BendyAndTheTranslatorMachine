using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200002A RID: 42
	public abstract class PostProcessingComponentRenderTexture<T> : PostProcessingComponent<T> where T : PostProcessingModel
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x00006FF7 File Offset: 0x000051F7
		public virtual void Prepare(Material material)
		{
		}
	}
}
