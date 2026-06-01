using System;
using UnityEngine;

// Token: 0x0200021E RID: 542
[ExecuteInEditMode]
public class BrightnessImageEffect : MonoBehaviour
{
	// Token: 0x0600169A RID: 5786 RVA: 0x00079860 File Offset: 0x00077A60
	public void SetBrightness(float _ammount)
	{
		this.PostProcessMat.SetFloat("_Brightness", _ammount);
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x00079873 File Offset: 0x00077A73
	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		Graphics.Blit(src, dest, this.PostProcessMat);
	}

	// Token: 0x040014D6 RID: 5334
	public Material PostProcessMat;
}
