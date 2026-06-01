using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D2 RID: 210
public class CH4FairGameTarget : TMGMonoBehaviour
{
	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00040CC0 File Offset: 0x0003EEC0
	// (set) Token: 0x06000A2B RID: 2603 RVA: 0x00040CC8 File Offset: 0x0003EEC8
	public Collider HitCollider { get; private set; }

	// Token: 0x06000A2C RID: 2604 RVA: 0x00040CD4 File Offset: 0x0003EED4
	public override void Init()
	{
		base.Init();
		this.m_HitPosition = base.transform.localPosition.y;
		this.m_HidePosition = this.m_HitPosition - 2.9f;
		this.HitCollider = base.GetComponent<Collider>();
		bool flag = Random.value < 0.5f;
		this.m_GoodTarget.SetActive(flag);
		this.m_BadTarget.SetActive(!flag);
	}

	// Token: 0x06000A2D RID: 2605 RVA: 0x00040D44 File Offset: 0x0003EF44
	public Tweener Setup()
	{
		this.DisableCollider();
		base.transform.DOKill(false);
		base.transform.DOLocalRotate(Vector3.zero, 0.25f, RotateMode.Fast);
		return base.transform.DOLocalMoveY(this.m_HidePosition, 0.25f, false).SetEase(Ease.InQuad);
	}

	// Token: 0x06000A2E RID: 2606 RVA: 0x00040D98 File Offset: 0x0003EF98
	public Tweener DOShowGood()
	{
		this.IsBad = false;
		this.m_GoodTarget.SetActive(true);
		this.m_BadTarget.SetActive(false);
		return this.DOShow();
	}

	// Token: 0x06000A2F RID: 2607 RVA: 0x00040DBF File Offset: 0x0003EFBF
	public Tweener DOShowBad()
	{
		this.IsBad = true;
		this.m_GoodTarget.SetActive(false);
		this.m_BadTarget.SetActive(true);
		return this.DOShow();
	}

	// Token: 0x06000A30 RID: 2608 RVA: 0x00040DE8 File Offset: 0x0003EFE8
	public Tweener DOShow()
	{
		base.transform.DOKill(false);
		base.transform.DOLocalRotate(Vector3.zero, 0.12f, RotateMode.Fast);
		return base.transform.DOLocalMoveY(this.m_HitPosition, 0.12f, false).SetEase(Ease.InOutQuad);
	}

	// Token: 0x06000A31 RID: 2609 RVA: 0x00040E38 File Offset: 0x0003F038
	public Tweener DOHide()
	{
		base.transform.DOKill(false);
		base.transform.DOLocalRotate(Vector3.zero, 0.13f, RotateMode.Fast);
		return base.transform.DOLocalMoveY(this.m_HidePosition, 0.13f, false).SetEase(Ease.InOutQuad);
	}

	// Token: 0x06000A32 RID: 2610 RVA: 0x00040E88 File Offset: 0x0003F088
	public void Hit()
	{
		this.DisableCollider();
		base.transform.DOKill(false);
		base.transform.DOLocalRotate(new Vector3(0f, 0f, 90f), 0.2f, RotateMode.Fast).SetEase(Ease.OutBounce);
		base.transform.DOLocalMoveY(this.m_HidePosition, 0.2f, false).SetDelay(0.3f).SetEase(Ease.InQuad);
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x00040EFD File Offset: 0x0003F0FD
	public void EnableCollider()
	{
		this.HitCollider.enabled = true;
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x00040F0B File Offset: 0x0003F10B
	public void DisableCollider()
	{
		this.HitCollider.enabled = false;
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x00040F19 File Offset: 0x0003F119
	protected override void OnDisposed()
	{
		base.transform.DOKill(false);
		base.OnDisposed();
	}

	// Token: 0x04000904 RID: 2308
	[Header("Targets")]
	[SerializeField]
	private GameObject m_GoodTarget;

	// Token: 0x04000905 RID: 2309
	[SerializeField]
	private GameObject m_BadTarget;

	// Token: 0x04000906 RID: 2310
	private float m_HitPosition;

	// Token: 0x04000907 RID: 2311
	private float m_HidePosition;

	// Token: 0x04000909 RID: 2313
	public bool IsBad;
}
