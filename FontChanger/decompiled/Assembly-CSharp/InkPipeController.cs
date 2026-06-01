using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020001CE RID: 462
public class InkPipeController : TMGMonoBehaviour
{
	// Token: 0x060013DE RID: 5086 RVA: 0x0006CE99 File Offset: 0x0006B099
	public void TurnOn()
	{
		this.m_PipeContainer.DOKill(false);
		this.m_PipeContainer.DOScaleZ(this.m_ScaleAmount, 0.2f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
	}

	// Token: 0x060013DF RID: 5087 RVA: 0x0006CECC File Offset: 0x0006B0CC
	public void TurnOff()
	{
		this.m_PipeContainer.DOKill(false);
		this.m_PipeContainer.DOScale(1f, 0.5f).SetEase(Ease.OutQuad);
	}

	// Token: 0x060013E0 RID: 5088 RVA: 0x0006CEF7 File Offset: 0x0006B0F7
	protected override void OnDisposed()
	{
		this.m_PipeContainer.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x040012B6 RID: 4790
	[Header("Transforms")]
	[SerializeField]
	private Transform m_PipeContainer;

	// Token: 0x040012B7 RID: 4791
	[Header("Options")]
	[SerializeField]
	private float m_ScaleAmount = 1.05f;
}
