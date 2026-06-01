using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000078 RID: 120
	public sealed class PostProcessBundle
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000EBE2 File Offset: 0x0000CDE2
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000EBEA File Offset: 0x0000CDEA
		public PostProcessAttribute attribute { get; private set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000EBF3 File Offset: 0x0000CDF3
		// (set) Token: 0x060001EB RID: 491 RVA: 0x0000EBFB File Offset: 0x0000CDFB
		public PostProcessEffectSettings settings { get; private set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0000EC04 File Offset: 0x0000CE04
		internal PostProcessEffectRenderer renderer
		{
			get
			{
				if (this.m_Renderer == null)
				{
					Type renderer = this.attribute.renderer;
					this.m_Renderer = (PostProcessEffectRenderer)Activator.CreateInstance(renderer);
					this.m_Renderer.SetSettings(this.settings);
					this.m_Renderer.Init();
				}
				return this.m_Renderer;
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000EC58 File Offset: 0x0000CE58
		internal PostProcessBundle(PostProcessEffectSettings settings)
		{
			this.settings = settings;
			this.attribute = settings.GetType().GetAttribute<PostProcessAttribute>();
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000EC78 File Offset: 0x0000CE78
		internal void Release()
		{
			if (this.m_Renderer != null)
			{
				this.m_Renderer.Release();
			}
			RuntimeUtilities.Destroy(this.settings);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000EC98 File Offset: 0x0000CE98
		internal void ResetHistory()
		{
			if (this.m_Renderer != null)
			{
				this.m_Renderer.ResetHistory();
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000ECAD File Offset: 0x0000CEAD
		internal T CastSettings<T>() where T : PostProcessEffectSettings
		{
			return (T)((object)this.settings);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000ECBA File Offset: 0x0000CEBA
		internal T CastRenderer<T>() where T : PostProcessEffectRenderer
		{
			return (T)((object)this.renderer);
		}

		// Token: 0x04000182 RID: 386
		private PostProcessEffectRenderer m_Renderer;
	}
}
