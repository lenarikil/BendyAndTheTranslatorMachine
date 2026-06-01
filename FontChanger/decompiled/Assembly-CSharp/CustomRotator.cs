using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x0200020B RID: 523
public class CustomRotator : TMGMonoBehaviour
{
	// Token: 0x0600161B RID: 5659 RVA: 0x000778EC File Offset: 0x00075AEC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Rotator = ((this.m_RotatorTransform != null) ? this.m_RotatorTransform : base.transform);
		if (this.m_Renderer == null)
		{
			this.m_Renderer = base.GetComponent<Renderer>();
		}
		this.m_RotationTween = this.m_Rotator.DOLocalRotate(this.m_Rotation, this.m_Duration, RotateMode.LocalAxisAdd).SetEase(this.m_Ease).SetLoops(this.m_Loops, this.m_LoopType);
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x00077978 File Offset: 0x00075B78
	private void Update()
	{
		if (this.m_Renderer == null || this.m_RotationTween == null || GameManager.Instance.isPaused)
		{
			return;
		}
		if (this.m_Renderer.isVisible)
		{
			if (!this.m_RotationTween.IsPlaying())
			{
				this.m_RotationTween.Play<Tweener>();
				return;
			}
		}
		else if (this.m_RotationTween.IsPlaying())
		{
			this.m_RotationTween.Pause<Tweener>();
		}
	}

	// Token: 0x0600161D RID: 5661 RVA: 0x000779E8 File Offset: 0x00075BE8
	protected override void OnDisposed()
	{
		if (this.m_RotationTween != null)
		{
			this.m_RotationTween.Kill(false);
			this.m_RotationTween = null;
		}
		this.m_Rotator.DOKill(false);
		this.m_Rotator = null;
		this.m_Renderer = null;
		base.OnDisposed();
	}

	// Token: 0x04001477 RID: 5239
	[Header("[For Child Rotating Only]")]
	[SerializeField]
	private Transform m_RotatorTransform;

	// Token: 0x04001478 RID: 5240
	[SerializeField]
	private Renderer m_Renderer;

	// Token: 0x04001479 RID: 5241
	[Header("Duration")]
	[SerializeField]
	private float m_Duration = 1f;

	// Token: 0x0400147A RID: 5242
	[Header("Relative Rotation")]
	[SerializeField]
	private Vector3 m_Rotation;

	// Token: 0x0400147B RID: 5243
	[Header("Ease")]
	[SerializeField]
	private Ease m_Ease = Ease.Linear;

	// Token: 0x0400147C RID: 5244
	[Header("Loops (-1 is infinite)")]
	[SerializeField]
	private int m_Loops;

	// Token: 0x0400147D RID: 5245
	[SerializeField]
	private LoopType m_LoopType;

	// Token: 0x0400147E RID: 5246
	private Transform m_Rotator;

	// Token: 0x0400147F RID: 5247
	private Tweener m_RotationTween;
}
