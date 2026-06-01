using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000027 RID: 39
	public abstract class PostProcessingComponentBase
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x00006FAA File Offset: 0x000051AA
		public virtual DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.None;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000D6 RID: 214
		public abstract bool active { get; }

		// Token: 0x060000D7 RID: 215 RVA: 0x00006FAD File Offset: 0x000051AD
		public virtual void OnEnable()
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006FAF File Offset: 0x000051AF
		public virtual void OnDisable()
		{
		}

		// Token: 0x060000D9 RID: 217
		public abstract PostProcessingModel GetModel();

		// Token: 0x04000063 RID: 99
		public PostProcessingContext context;
	}
}
