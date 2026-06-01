using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000FD RID: 253
public class CH5BendyHandGrab : TMGMonoBehaviour
{
	// Token: 0x1400003B RID: 59
	// (add) Token: 0x06000C00 RID: 3072 RVA: 0x0004CABC File Offset: 0x0004ACBC
	// (remove) Token: 0x06000C01 RID: 3073 RVA: 0x0004CAF4 File Offset: 0x0004ACF4
	public event EventHandler OnComplete;

	// Token: 0x06000C02 RID: 3074 RVA: 0x0004CB29 File Offset: 0x0004AD29
	public override void InitOnComplete()
	{
		this.m_HandAnimator.gameObject.SetActive(false);
		this.m_BoatAnimator.gameObject.SetActive(false);
		base.InitOnComplete();
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x0004CB53 File Offset: 0x0004AD53
	public void Activate()
	{
		this.m_HandAnimator.gameObject.SetActive(true);
		this.m_BoatAnimator.gameObject.SetActive(true);
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x0004CB78 File Offset: 0x0004AD78
	public void Play()
	{
		GameManager.Instance.AudioManager.Play("Audio/SFX/sfx_BendyHand_Alice_Tom_Boat_Sink_Sequence", AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Wave.AddWave(base.transform.position, 15f, 0.05f, 30f);
		this.m_HandAnimator.SetTrigger("Play");
		this.m_BoatAnimator.SetTrigger("Play");
		DOTween.Sequence().InsertCallback(9f, delegate
		{
			this.m_Wave.AddWave(base.transform.position, 7.5f, 0.06f, 3f);
		});
		DOTween.Sequence().InsertCallback(15f, delegate
		{
			this.OnComplete.Send(this);
		});
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x0004CC1A File Offset: 0x0004AE1A
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000AD1 RID: 2769
	[SerializeField]
	private Animator m_HandAnimator;

	// Token: 0x04000AD2 RID: 2770
	[SerializeField]
	private Animator m_BoatAnimator;

	// Token: 0x04000AD3 RID: 2771
	[SerializeField]
	private RiverWaves m_Wave;
}
