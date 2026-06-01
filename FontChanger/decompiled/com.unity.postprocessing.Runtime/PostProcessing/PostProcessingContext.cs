using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200002B RID: 43
	public class PostProcessingContext
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00007001 File Offset: 0x00005201
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00007009 File Offset: 0x00005209
		public bool interrupted { get; private set; }

		// Token: 0x060000E8 RID: 232 RVA: 0x00007012 File Offset: 0x00005212
		public void Interrupt()
		{
			this.interrupted = true;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000701B File Offset: 0x0000521B
		public PostProcessingContext Reset()
		{
			this.profile = null;
			this.camera = null;
			this.materialFactory = null;
			this.renderTextureFactory = null;
			this.interrupted = false;
			return this;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00007041 File Offset: 0x00005241
		public bool isGBufferAvailable
		{
			get
			{
				return this.camera.actualRenderingPath == RenderingPath.DeferredShading;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00007051 File Offset: 0x00005251
		public bool isHdr
		{
			get
			{
				return this.camera.allowHDR;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000EC RID: 236 RVA: 0x0000705E File Offset: 0x0000525E
		public int width
		{
			get
			{
				return this.camera.pixelWidth;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000706B File Offset: 0x0000526B
		public int height
		{
			get
			{
				return this.camera.pixelHeight;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00007078 File Offset: 0x00005278
		public Rect viewport
		{
			get
			{
				return this.camera.rect;
			}
		}

		// Token: 0x04000065 RID: 101
		public PostProcessingProfile profile;

		// Token: 0x04000066 RID: 102
		public Camera camera;

		// Token: 0x04000067 RID: 103
		public MaterialFactory materialFactory;

		// Token: 0x04000068 RID: 104
		public RenderTextureFactory renderTextureFactory;
	}
}
