using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000AC RID: 172
public class CH3MechDoor : TMGMonoBehaviour
{
	// Token: 0x14000020 RID: 32
	// (add) Token: 0x060007FF RID: 2047 RVA: 0x000332D0 File Offset: 0x000314D0
	// (remove) Token: 0x06000800 RID: 2048 RVA: 0x00033308 File Offset: 0x00031508
	public event EventHandler OnOpen;

	// Token: 0x14000021 RID: 33
	// (add) Token: 0x06000801 RID: 2049 RVA: 0x00033340 File Offset: 0x00031540
	// (remove) Token: 0x06000802 RID: 2050 RVA: 0x00033378 File Offset: 0x00031578
	public event EventHandler OnClose;

	// Token: 0x06000803 RID: 2051 RVA: 0x000333AD File Offset: 0x000315AD
	public void ForceOpen()
	{
		this.m_LeftDoor.localPosition = new Vector3(0f, 0f, -3.4f);
		this.m_RightDoor.localPosition = new Vector3(0f, 0f, 3.4f);
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x000333ED File Offset: 0x000315ED
	public void Open()
	{
		this.Open(this.m_BaseSpeed);
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x000333FC File Offset: 0x000315FC
	public void Open(float speed)
	{
		this.ResetSequence();
		this.m_Sequence.Insert(0f, this.m_LeftDoor.DOLocalMoveZ(-3.4f, speed, false).SetEase(Ease.InOutQuad));
		this.m_Sequence.Insert(0f, this.m_RightDoor.DOLocalMoveZ(3.4f, speed, false).SetEase(Ease.InOutQuad));
		this.m_Sequence.OnComplete(new TweenCallback(this.OpenOnComplete));
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x00033479 File Offset: 0x00031679
	private void OpenOnComplete()
	{
		this.OnOpen.Send(this);
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x00033487 File Offset: 0x00031687
	public void ForceClose()
	{
		this.m_LeftDoor.localPosition = Vector3.zero;
		this.m_RightDoor.localPosition = Vector3.zero;
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x000334A9 File Offset: 0x000316A9
	public void Close()
	{
		this.Close(this.m_BaseSpeed);
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x000334B8 File Offset: 0x000316B8
	public void Close(float speed)
	{
		this.ResetSequence();
		this.m_Sequence.Insert(0f, this.m_LeftDoor.DOLocalMoveZ(0f, speed, false).SetEase(Ease.InOutQuad));
		this.m_Sequence.Insert(0f, this.m_RightDoor.DOLocalMoveZ(0f, speed, false).SetEase(Ease.InOutQuad));
		this.m_Sequence.OnComplete(new TweenCallback(this.CloseOnComplete));
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00033535 File Offset: 0x00031735
	private void CloseOnComplete()
	{
		this.OnClose.Send(this);
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x00033543 File Offset: 0x00031743
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00033556 File Offset: 0x00031756
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x00033573 File Offset: 0x00031773
	protected override void OnDisposed()
	{
		this.KillSequence();
		this.OnOpen = null;
		this.OnClose = null;
		base.OnDisposed();
	}

	// Token: 0x04000716 RID: 1814
	[SerializeField]
	private Transform m_LeftDoor;

	// Token: 0x04000717 RID: 1815
	[SerializeField]
	private Transform m_RightDoor;

	// Token: 0x04000718 RID: 1816
	private Sequence m_Sequence;

	// Token: 0x04000719 RID: 1817
	private float m_BaseSpeed = 5f;
}
