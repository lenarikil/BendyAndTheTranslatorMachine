using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200008D RID: 141
	public sealed class PropertySheet
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0001304D File Offset: 0x0001124D
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x00013055 File Offset: 0x00011255
		public MaterialPropertyBlock properties { get; private set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0001305E File Offset: 0x0001125E
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x00013066 File Offset: 0x00011266
		internal Material material { get; private set; }

		// Token: 0x060002C5 RID: 709 RVA: 0x0001306F File Offset: 0x0001126F
		internal PropertySheet(Material material)
		{
			this.material = material;
			this.properties = new MaterialPropertyBlock();
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00013089 File Offset: 0x00011289
		public void ClearKeywords()
		{
			this.material.shaderKeywords = null;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00013097 File Offset: 0x00011297
		public void EnableKeyword(string keyword)
		{
			this.material.EnableKeyword(keyword);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000130A5 File Offset: 0x000112A5
		public void DisableKeyword(string keyword)
		{
			this.material.DisableKeyword(keyword);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000130B3 File Offset: 0x000112B3
		internal void Release()
		{
			RuntimeUtilities.Destroy(this.material);
			this.material = null;
		}
	}
}
