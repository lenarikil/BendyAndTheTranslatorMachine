using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200010E RID: 270
public class CH5VaultDoor : TMGMonoBehaviour
{
	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x06000D01 RID: 3329 RVA: 0x00050BD4 File Offset: 0x0004EDD4
	public Transform AttackLocation
	{
		get
		{
			return this.m_AttackLocation;
		}
	}

	// Token: 0x06000D02 RID: 3330 RVA: 0x00050BDC File Offset: 0x0004EDDC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_SmashedDoor.SetActive(false);
		this.m_OcclusionPortal = base.gameObject.GetComponent<OcclusionPortal>();
		if (this.m_OcclusionPortal)
		{
			this.m_OcclusionPortal.open = false;
		}
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x00050C1A File Offset: 0x0004EE1A
	public void Open()
	{
		this.ForceOpen();
	}

	// Token: 0x06000D04 RID: 3332 RVA: 0x00050C22 File Offset: 0x0004EE22
	public void ForceOpen()
	{
		if (this.m_OcclusionPortal)
		{
			this.m_OcclusionPortal.open = true;
		}
		this.SmashDoor();
	}

	// Token: 0x06000D05 RID: 3333 RVA: 0x00050C43 File Offset: 0x0004EE43
	private void SmashDoor()
	{
		this.m_ClosedDoor.SetActive(false);
		this.m_SmashedDoor.SetActive(true);
	}

	// Token: 0x06000D06 RID: 3334 RVA: 0x00050C5D File Offset: 0x0004EE5D
	protected override void OnDisposed()
	{
		this.m_OcclusionPortal = null;
		base.OnDisposed();
	}

	// Token: 0x04000B66 RID: 2918
	[SerializeField]
	private GameObject m_ClosedDoor;

	// Token: 0x04000B67 RID: 2919
	[SerializeField]
	private GameObject m_SmashedDoor;

	// Token: 0x04000B68 RID: 2920
	[SerializeField]
	private Transform m_AttackLocation;

	// Token: 0x04000B69 RID: 2921
	private OcclusionPortal m_OcclusionPortal;
}
