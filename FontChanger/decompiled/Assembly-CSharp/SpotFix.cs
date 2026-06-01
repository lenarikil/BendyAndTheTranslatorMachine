using System;
using UnityEngine;

// Token: 0x0200021F RID: 543
[ExecuteInEditMode]
public class SpotFix : MonoBehaviour
{
	// Token: 0x0600169D RID: 5789 RVA: 0x0007988A File Offset: 0x00077A8A
	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		Graphics.Blit(src, dest, this.PostProcessMat);
	}

	// Token: 0x040014D7 RID: 5335
	public Material PostProcessMat;
}
