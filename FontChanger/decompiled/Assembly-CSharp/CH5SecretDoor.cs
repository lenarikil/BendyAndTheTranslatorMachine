using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x0200010A RID: 266
public class CH5SecretDoor : TMGMonoBehaviour
{
	// Token: 0x06000CE6 RID: 3302 RVA: 0x000506FA File Offset: 0x0004E8FA
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Portal = base.GetComponent<OcclusionPortal>();
		if (this.m_Portal)
		{
			this.m_Portal.open = false;
		}
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x00050728 File Offset: 0x0004E928
	public void Open()
	{
		if (this.m_Portal)
		{
			this.m_Portal.open = true;
		}
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(0f, this.m_Door.DOLocalMove(this.m_PushLocation.localPosition, 1f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(1f, this.m_Door.DOLocalMove(this.m_SlideLocation.localPosition, 2f, false).SetEase(Ease.InOutQuad));
	}

	// Token: 0x06000CE8 RID: 3304 RVA: 0x000507AE File Offset: 0x0004E9AE
	public void ForceOpen()
	{
		if (this.m_Portal)
		{
			this.m_Portal.open = true;
		}
		this.m_Door.localPosition = this.m_SlideLocation.localPosition;
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x000507DF File Offset: 0x0004E9DF
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000B5A RID: 2906
	[SerializeField]
	private Transform m_Door;

	// Token: 0x04000B5B RID: 2907
	[SerializeField]
	private Transform m_PushLocation;

	// Token: 0x04000B5C RID: 2908
	[SerializeField]
	private Transform m_SlideLocation;

	// Token: 0x04000B5D RID: 2909
	private OcclusionPortal m_Portal;
}
