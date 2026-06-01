using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200007D RID: 125
	public abstract class PostProcessEffectRenderer
	{
		// Token: 0x0600020D RID: 525 RVA: 0x0000F5DC File Offset: 0x0000D7DC
		public virtual void Init()
		{
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000F5DE File Offset: 0x0000D7DE
		public virtual DepthTextureMode GetCameraFlags()
		{
			return DepthTextureMode.None;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000F5E1 File Offset: 0x0000D7E1
		public virtual void ResetHistory()
		{
			this.m_ResetHistory = true;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000F5EA File Offset: 0x0000D7EA
		public virtual void Release()
		{
			this.ResetHistory();
		}

		// Token: 0x06000211 RID: 529
		public abstract void Render(PostProcessRenderContext context);

		// Token: 0x06000212 RID: 530
		internal abstract void SetSettings(PostProcessEffectSettings settings);

		// Token: 0x040001A7 RID: 423
		protected bool m_ResetHistory = true;
	}
}
