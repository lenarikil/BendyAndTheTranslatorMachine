using System;
using UnityEngine;

// Token: 0x0200021D RID: 541
[ExecuteInEditMode]
public class AmplifyPostProcess : MonoBehaviour
{
	// Token: 0x06001698 RID: 5784 RVA: 0x00079849 File Offset: 0x00077A49
	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		Graphics.Blit(src, dest, this.PostProcessMat);
	}

	// Token: 0x040014D5 RID: 5333
	public Material PostProcessMat;
}
