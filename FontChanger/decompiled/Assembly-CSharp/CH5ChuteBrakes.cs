using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000102 RID: 258
public class CH5ChuteBrakes : Interactable
{
	// Token: 0x1400003E RID: 62
	// (add) Token: 0x06000C24 RID: 3108 RVA: 0x0004D258 File Offset: 0x0004B458
	// (remove) Token: 0x06000C25 RID: 3109 RVA: 0x0004D290 File Offset: 0x0004B490
	public event EventHandler OnGo;

	// Token: 0x06000C26 RID: 3110 RVA: 0x0004D2C5 File Offset: 0x0004B4C5
	public void Activate()
	{
		base.SetActive(true);
	}

	// Token: 0x06000C27 RID: 3111 RVA: 0x0004D2D0 File Offset: 0x0004B4D0
	public override void OnInteract()
	{
		base.SetActive(false);
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		S13AudioManager.Instance.InvokeEvent("evt_chute_brake_active", 0f);
		sequence.Insert(num, this.m_Handbrake.DOLocalRotate(new Vector3(-50f, 0f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
		sequence.InsertCallback(num, new TweenCallback(this.SendOnGo));
		for (int i = 0; i < this.m_Brakes.Length; i++)
		{
			Transform transform = this.m_Brakes[i];
			sequence.Insert(num, transform.DOLocalMoveY(-1.5f, 0.5f, false).SetEase(Ease.Linear));
		}
		num += 5f;
		sequence.Insert(num, this.m_Handbrake.DOLocalRotate(new Vector3(0f, 0f, 0f), 0.5f, RotateMode.Fast).SetEase(Ease.Linear));
		for (int j = 0; j < this.m_Brakes.Length; j++)
		{
			Transform transform2 = this.m_Brakes[j];
			sequence.Insert(num, transform2.DOLocalMoveY(0f, 0.5f, false).SetEase(Ease.Linear));
		}
		sequence.OnComplete(new TweenCallback(this.InteractOnComplete));
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x0004D416 File Offset: 0x0004B616
	private void InteractOnComplete()
	{
		base.SetActive(true);
	}

	// Token: 0x06000C29 RID: 3113 RVA: 0x0004D41F File Offset: 0x0004B61F
	private void SendOnGo()
	{
		this.OnGo.Send(this);
	}

	// Token: 0x06000C2A RID: 3114 RVA: 0x0004D42D File Offset: 0x0004B62D
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000AE4 RID: 2788
	[SerializeField]
	private Transform m_Handbrake;

	// Token: 0x04000AE5 RID: 2789
	[SerializeField]
	private Transform[] m_Brakes;
}
