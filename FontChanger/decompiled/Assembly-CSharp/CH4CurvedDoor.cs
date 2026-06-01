using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D0 RID: 208
public class CH4CurvedDoor : TMGMonoBehaviour
{
	// Token: 0x14000034 RID: 52
	// (add) Token: 0x06000A10 RID: 2576 RVA: 0x0004083C File Offset: 0x0003EA3C
	// (remove) Token: 0x06000A11 RID: 2577 RVA: 0x00040874 File Offset: 0x0003EA74
	public event EventHandler OnOpen;

	// Token: 0x14000035 RID: 53
	// (add) Token: 0x06000A12 RID: 2578 RVA: 0x000408AC File Offset: 0x0003EAAC
	// (remove) Token: 0x06000A13 RID: 2579 RVA: 0x000408E4 File Offset: 0x0003EAE4
	public event EventHandler OnClose;

	// Token: 0x06000A14 RID: 2580 RVA: 0x00040919 File Offset: 0x0003EB19
	public override void Init()
	{
		base.Init();
		this.m_Portal = base.GetComponent<OcclusionPortal>();
	}

	// Token: 0x06000A15 RID: 2581 RVA: 0x00040930 File Offset: 0x0003EB30
	public void ForceOpen()
	{
		this.m_Portal.open = true;
		this.m_DoorLeft.localEulerAngles = new Vector3(0f, -80f, 0f);
		this.m_DoorRight.localEulerAngles = new Vector3(0f, 80f, 0f);
	}

	// Token: 0x06000A16 RID: 2582 RVA: 0x00040987 File Offset: 0x0003EB87
	public void Open()
	{
		this.m_Portal.open = true;
		this.Open(this.m_BaseSpeed);
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x000409A4 File Offset: 0x0003EBA4
	public void Open(float speed)
	{
		this.m_Portal.open = true;
		this.ResetSequence();
		this.m_Sequence.Insert(0f, this.m_DoorLeft.DOLocalRotate(new Vector3(0f, -80f, 0f), speed, RotateMode.Fast).SetEase(Ease.InOutQuad));
		this.m_Sequence.Insert(0f, this.m_DoorRight.DOLocalRotate(new Vector3(0f, 80f, 0f), speed, RotateMode.Fast).SetEase(Ease.InOutQuad));
		this.m_Sequence.OnComplete(new TweenCallback(this.OpenOnComplete));
	}

	// Token: 0x06000A18 RID: 2584 RVA: 0x00040A4B File Offset: 0x0003EC4B
	private void OpenOnComplete()
	{
		this.OnOpen.Send(this);
	}

	// Token: 0x06000A19 RID: 2585 RVA: 0x00040A59 File Offset: 0x0003EC59
	public void ForceClose()
	{
		this.m_Portal.open = false;
		this.m_DoorLeft.localEulerAngles = Vector3.zero;
		this.m_DoorRight.localEulerAngles = Vector3.zero;
	}

	// Token: 0x06000A1A RID: 2586 RVA: 0x00040A87 File Offset: 0x0003EC87
	public void Close()
	{
		this.Close(this.m_BaseSpeed);
	}

	// Token: 0x06000A1B RID: 2587 RVA: 0x00040A98 File Offset: 0x0003EC98
	public void Close(float speed)
	{
		this.ResetSequence();
		this.m_Sequence.Insert(0f, this.m_DoorLeft.DOLocalRotate(Vector3.zero, speed, RotateMode.Fast).SetEase(Ease.InOutQuad));
		this.m_Sequence.Insert(0f, this.m_DoorRight.DOLocalRotate(Vector3.zero, speed, RotateMode.Fast).SetEase(Ease.InOutQuad));
		this.m_Sequence.OnComplete(new TweenCallback(this.CloseOnComplete));
	}

	// Token: 0x06000A1C RID: 2588 RVA: 0x00040B15 File Offset: 0x0003ED15
	private void CloseOnComplete()
	{
		this.m_Portal.open = false;
		this.OnClose.Send(this);
	}

	// Token: 0x06000A1D RID: 2589 RVA: 0x00040B2F File Offset: 0x0003ED2F
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_Sequence = DOTween.Sequence();
	}

	// Token: 0x06000A1E RID: 2590 RVA: 0x00040B42 File Offset: 0x0003ED42
	private void KillSequence()
	{
		if (this.m_Sequence != null)
		{
			this.m_Sequence.Kill(false);
			this.m_Sequence = null;
		}
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x00040B5F File Offset: 0x0003ED5F
	protected override void OnDisposed()
	{
		this.KillSequence();
		this.OnOpen = null;
		this.OnClose = null;
		base.OnDisposed();
	}

	// Token: 0x040008FA RID: 2298
	[SerializeField]
	private Transform m_DoorLeft;

	// Token: 0x040008FB RID: 2299
	[SerializeField]
	private Transform m_DoorRight;

	// Token: 0x040008FC RID: 2300
	private Sequence m_Sequence;

	// Token: 0x040008FD RID: 2301
	private OcclusionPortal m_Portal;

	// Token: 0x040008FE RID: 2302
	private float m_BaseSpeed = 5f;
}
