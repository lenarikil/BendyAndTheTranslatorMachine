using System;
using System.Collections;
using TMG.Core;
using UnityEngine;

// Token: 0x02000181 RID: 385
public class Broken_Mesh_Dissolve : TMGMonoBehaviour
{
	// Token: 0x06001144 RID: 4420 RVA: 0x000625EC File Offset: 0x000607EC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Renderers = base.GetComponentsInChildren<MeshRenderer>();
		this.m_MaterialProperties = new MaterialPropertyBlock();
		for (int i = 0; i < this.m_Renderers.Length; i++)
		{
			if (i == 0)
			{
				this.m_MaterialProperties.SetTexture("_MainTex", this.m_Renderers[i].sharedMaterial.mainTexture);
			}
			this.m_Renderers[i].sharedMaterial = GameManager.Instance.AssetManager.GetAsset<Material>("DissolveMaterial");
			this.m_Renderers[i].SetPropertyBlock(this.m_MaterialProperties);
		}
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x00062682 File Offset: 0x00060882
	public override void OnEnable()
	{
		base.OnEnable();
		base.StartCoroutine(this.FadeOut());
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x00062697 File Offset: 0x00060897
	private IEnumerator FadeOut()
	{
		yield return new WaitForSeconds(15f);
		while (this.m_FadeAmmount < 1f)
		{
			if (!base.IsDisposed || !GameManager.Instance.isPaused)
			{
				this.m_MaterialProperties.SetFloat("_Dissolve", this.m_FadeAmmount += Time.deltaTime / 2f);
				for (int i = 0; i < this.m_Renderers.Length; i++)
				{
					this.m_Renderers[i].SetPropertyBlock(this.m_MaterialProperties);
				}
			}
			yield return new WaitForEndOfFrame();
		}
		base.Dispose();
		yield break;
	}

	// Token: 0x04001099 RID: 4249
	private MeshRenderer[] m_Renderers;

	// Token: 0x0400109A RID: 4250
	private MaterialPropertyBlock m_MaterialProperties;

	// Token: 0x0400109B RID: 4251
	private float m_FadeAmmount;
}
