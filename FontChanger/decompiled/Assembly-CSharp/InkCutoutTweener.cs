using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020001C6 RID: 454
public class InkCutoutTweener : TMGMonoBehaviour
{
	// Token: 0x060013BF RID: 5055 RVA: 0x0006C9AF File Offset: 0x0006ABAF
	public override void Init()
	{
		base.Init();
		this.m_MeshRenderers = this.m_MeshRendererParent.GetComponentsInChildren<MeshRenderer>();
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x0006C9C8 File Offset: 0x0006ABC8
	public override void OnEnable()
	{
		if (!this.m_OnEnable)
		{
			return;
		}
		for (int i = 0; i < this.m_MeshRenderers.Length; i++)
		{
			MeshRenderer meshRenderer = this.m_MeshRenderers[i];
			if (meshRenderer.material.HasProperty("_Cutout"))
			{
				meshRenderer.material.SetFloat("_Cutout", 0.05f);
				meshRenderer.material.DOFloat(0.5f, "_Cutout", 0.75f).SetEase(Ease.Linear);
			}
		}
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x0006CA44 File Offset: 0x0006AC44
	protected override void OnDisposed()
	{
		for (int i = 0; i < this.m_MeshRenderers.Length; i++)
		{
			this.m_MeshRenderers[i].material.DOKill(false);
		}
		base.OnDisposed();
	}

	// Token: 0x04001290 RID: 4752
	[SerializeField]
	private bool m_OnEnable = true;

	// Token: 0x04001291 RID: 4753
	[SerializeField]
	private Transform m_MeshRendererParent;

	// Token: 0x04001292 RID: 4754
	private MeshRenderer[] m_MeshRenderers;
}
