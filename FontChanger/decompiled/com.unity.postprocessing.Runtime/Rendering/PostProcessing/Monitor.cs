using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000069 RID: 105
	public abstract class Monitor
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060001AA RID: 426 RVA: 0x0000E060 File Offset: 0x0000C260
		// (set) Token: 0x060001AB RID: 427 RVA: 0x0000E068 File Offset: 0x0000C268
		public RenderTexture output { get; protected set; }

		// Token: 0x060001AC RID: 428 RVA: 0x0000E071 File Offset: 0x0000C271
		public bool IsRequestedAndSupported(PostProcessRenderContext context)
		{
			return this.requested && SystemInfo.supportsComputeShaders && !RuntimeUtilities.isAndroidOpenGL && this.ShaderResourcesAvailable(context);
		}

		// Token: 0x060001AD RID: 429
		internal abstract bool ShaderResourcesAvailable(PostProcessRenderContext context);

		// Token: 0x060001AE RID: 430 RVA: 0x0000E092 File Offset: 0x0000C292
		internal virtual bool NeedsHalfRes()
		{
			return false;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000E098 File Offset: 0x0000C298
		protected void CheckOutput(int width, int height)
		{
			if (this.output == null || !this.output.IsCreated() || this.output.width != width || this.output.height != height)
			{
				RuntimeUtilities.Destroy(this.output);
				this.output = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
				{
					anisoLevel = 0,
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					useMipMap = false
				};
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000E112 File Offset: 0x0000C312
		internal virtual void OnEnable()
		{
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000E114 File Offset: 0x0000C314
		internal virtual void OnDisable()
		{
			RuntimeUtilities.Destroy(this.output);
		}

		// Token: 0x060001B2 RID: 434
		internal abstract void Render(PostProcessRenderContext context);

		// Token: 0x0400016B RID: 363
		internal bool requested;
	}
}
