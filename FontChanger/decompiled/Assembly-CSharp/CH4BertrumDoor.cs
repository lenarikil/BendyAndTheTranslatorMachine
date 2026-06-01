using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000CA RID: 202
public class CH4BertrumDoor : TMGMonoBehaviour
{
	// Token: 0x060009A4 RID: 2468 RVA: 0x0003E635 File Offset: 0x0003C835
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_OriginRotation = this.m_LeftDoor.localEulerAngles;
	}

	// Token: 0x060009A5 RID: 2469 RVA: 0x0003E650 File Offset: 0x0003C850
	public void Open()
	{
		this.ResetSequence();
		Vector3 originRotation = this.m_OriginRotation;
		originRotation.z += 100f;
		Vector3 originRotation2 = this.m_OriginRotation;
		originRotation2.z -= 100f;
		this.m_Sequence.Insert(0f, this.m_LeftDoor.DOLocalRotate(originRotation, 0.5f, RotateMode.Fast).SetEase(Ease.OutBounce));
		this.m_Sequence.Insert(0f, this.m_RightDoor.DOLocalRotate(originRotation2, 0.5f, RotateMode.Fast).SetEase(Ease.OutBounce));
	}

	// Token: 0x060009A6 RID: 2470 RVA: 0x0003E6E8 File Offset: 0x0003C8E8
	public void Close(float speed = 0.5f, Ease ease = Ease.OutBounce)
	{
		this.ResetSequence();
		this.m_Sequence.Insert(0f, this.m_LeftDoor.DOLocalRotate(this.m_OriginRotation, speed, RotateMode.Fast).SetEase(ease));
		this.m_Sequence.Insert(0f, this.m_RightDoor.DOLocalRotate(this.m_OriginRotation, speed, RotateMode.Fast).SetEase(ease));
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x0003E74F File Offset: 0x0003C94F
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x060009A8 RID: 2472 RVA: 0x0003E76C File Offset: 0x0003C96C
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x060009A9 RID: 2473 RVA: 0x0003E77F File Offset: 0x0003C97F
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040008A3 RID: 2211
	private const float DOOR_OPEN = 100f;

	// Token: 0x040008A4 RID: 2212
	[SerializeField]
	private Transform m_LeftDoor;

	// Token: 0x040008A5 RID: 2213
	[SerializeField]
	private Transform m_RightDoor;

	// Token: 0x040008A6 RID: 2214
	private Vector3 m_OriginRotation;

	// Token: 0x040008A7 RID: 2215
	private Sequence m_Sequence;
}
