using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000109 RID: 265
public class CH5SafehouseDoor : TMGMonoBehaviour
{
	// Token: 0x1400005A RID: 90
	// (add) Token: 0x06000CDB RID: 3291 RVA: 0x00050514 File Offset: 0x0004E714
	// (remove) Token: 0x06000CDC RID: 3292 RVA: 0x0005054C File Offset: 0x0004E74C
	public event EventHandler OnOpen;

	// Token: 0x06000CDD RID: 3293 RVA: 0x00050581 File Offset: 0x0004E781
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Portal = base.gameObject.GetComponent<OcclusionPortal>();
		if (this.m_Portal)
		{
			this.m_Portal.open = false;
		}
	}

	// Token: 0x06000CDE RID: 3294 RVA: 0x000505B3 File Offset: 0x0004E7B3
	public void ForceOpen()
	{
		if (this.m_Portal)
		{
			this.m_Portal.open = true;
		}
		this.m_Door.transform.localEulerAngles = new Vector3(0f, 135f, 0f);
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x000505F2 File Offset: 0x0004E7F2
	public void ForceClose()
	{
		if (this.m_Portal)
		{
			this.m_Portal.open = false;
		}
		this.m_Door.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
	}

	// Token: 0x06000CE0 RID: 3296 RVA: 0x00050631 File Offset: 0x0004E831
	public void CloseDoor()
	{
		this.m_Door.transform.DOLocalRotate(Vector3.zero, 1f, RotateMode.Fast).SetEase(Ease.InQuad).OnComplete(new TweenCallback(this.CloseDoorOnComplete));
	}

	// Token: 0x06000CE1 RID: 3297 RVA: 0x00050666 File Offset: 0x0004E866
	private void CloseDoorOnComplete()
	{
		if (this.m_Portal)
		{
			this.m_Portal.open = false;
		}
	}

	// Token: 0x06000CE2 RID: 3298 RVA: 0x00050684 File Offset: 0x0004E884
	public void OpenDoor()
	{
		if (this.m_Portal)
		{
			this.m_Portal.open = true;
		}
		this.m_Door.transform.DOLocalRotate(new Vector3(0f, 135f, 0f), 1f, RotateMode.Fast);
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x000506D5 File Offset: 0x0004E8D5
	private void SendOnOpen()
	{
		this.OnOpen.Send(this);
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x000506E3 File Offset: 0x0004E8E3
	protected override void OnDisposed()
	{
		this.OnOpen = null;
		base.OnDisposed();
	}

	// Token: 0x04000B58 RID: 2904
	[SerializeField]
	private Transform m_Door;

	// Token: 0x04000B59 RID: 2905
	private OcclusionPortal m_Portal;
}
