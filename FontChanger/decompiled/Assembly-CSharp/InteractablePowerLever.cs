using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x020001A1 RID: 417
public class InteractablePowerLever : Interactable
{
	// Token: 0x14000094 RID: 148
	// (add) Token: 0x0600122E RID: 4654 RVA: 0x00065F4C File Offset: 0x0006414C
	// (remove) Token: 0x0600122F RID: 4655 RVA: 0x00065F84 File Offset: 0x00064184
	public event EventHandler OnComplete;

	// Token: 0x06001230 RID: 4656 RVA: 0x00065FB9 File Offset: 0x000641B9
	public override void Init()
	{
		base.Init();
		base.SetActive(false);
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x00065FC8 File Offset: 0x000641C8
	public override void OnInteract()
	{
		base.OnInteract();
		base.SetActive(false);
		this.m_Lever.DOLocalRotate(new Vector3(0f, -85f, 0f), 0.75f, RotateMode.Fast).SetEase(Ease.OutBack).OnComplete(new TweenCallback(this.HandleLeverRotationOnComplete));
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x00066020 File Offset: 0x00064220
	private void HandleLeverRotationOnComplete()
	{
		this.OnComplete.Send(this);
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x0006602E File Offset: 0x0006422E
	public void ForceOpen()
	{
		base.SetActive(false);
		this.m_Lever.localEulerAngles = new Vector3(0f, -85f, 0f);
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x00066056 File Offset: 0x00064256
	protected override void OnDisposed()
	{
		this.m_Lever.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04001192 RID: 4498
	[Header("Options")]
	[SerializeField]
	private Transform m_Lever;
}
