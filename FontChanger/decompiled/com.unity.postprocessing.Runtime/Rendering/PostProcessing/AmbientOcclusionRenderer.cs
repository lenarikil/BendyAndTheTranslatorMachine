using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200003C RID: 60
	public sealed class AmbientOcclusionRenderer : PostProcessEffectRenderer<AmbientOcclusion>
	{
		// Token: 0x06000118 RID: 280 RVA: 0x00007AE9 File Offset: 0x00005CE9
		public override void Init()
		{
			if (this.m_Methods == null)
			{
				this.m_Methods = new IAmbientOcclusionMethod[]
				{
					new ScalableAO(base.settings),
					new MultiScaleVO(base.settings)
				};
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00007B1C File Offset: 0x00005D1C
		public bool IsAmbientOnly(PostProcessRenderContext context)
		{
			Camera camera = context.camera;
			return base.settings.ambientOnly.value && camera.actualRenderingPath == RenderingPath.DeferredShading && camera.allowHDR;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00007B53 File Offset: 0x00005D53
		public IAmbientOcclusionMethod Get()
		{
			return this.m_Methods[(int)base.settings.mode.value];
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00007B6C File Offset: 0x00005D6C
		public override DepthTextureMode GetCameraFlags()
		{
			return this.Get().GetCameraFlags();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00007B7C File Offset: 0x00005D7C
		public override void Release()
		{
			IAmbientOcclusionMethod[] methods = this.m_Methods;
			for (int i = 0; i < methods.Length; i++)
			{
				methods[i].Release();
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00007BA6 File Offset: 0x00005DA6
		public ScalableAO GetScalableAO()
		{
			return (ScalableAO)this.m_Methods[0];
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00007BB5 File Offset: 0x00005DB5
		public MultiScaleVO GetMultiScaleVO()
		{
			return (MultiScaleVO)this.m_Methods[1];
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00007BC4 File Offset: 0x00005DC4
		public override void Render(PostProcessRenderContext context)
		{
		}

		// Token: 0x040000A0 RID: 160
		private IAmbientOcclusionMethod[] m_Methods;
	}
}
