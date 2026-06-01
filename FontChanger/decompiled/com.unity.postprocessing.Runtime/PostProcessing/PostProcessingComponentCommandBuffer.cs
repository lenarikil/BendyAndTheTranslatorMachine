using System;
using UnityEngine.Rendering;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000029 RID: 41
	public abstract class PostProcessingComponentCommandBuffer<T> : PostProcessingComponent<T> where T : PostProcessingModel
	{
		// Token: 0x060000E0 RID: 224
		public abstract CameraEvent GetCameraEvent();

		// Token: 0x060000E1 RID: 225
		public abstract string GetName();

		// Token: 0x060000E2 RID: 226
		public abstract void PopulateCommandBuffer(CommandBuffer cb);
	}
}
