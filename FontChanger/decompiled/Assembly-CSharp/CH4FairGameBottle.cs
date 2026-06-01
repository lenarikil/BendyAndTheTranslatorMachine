using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D1 RID: 209
public class CH4FairGameBottle : TMGMonoBehaviour
{
	// Token: 0x14000036 RID: 54
	// (add) Token: 0x06000A21 RID: 2593 RVA: 0x00040B90 File Offset: 0x0003ED90
	// (remove) Token: 0x06000A22 RID: 2594 RVA: 0x00040BC8 File Offset: 0x0003EDC8
	public event EventHandler OnHit;

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00040BFD File Offset: 0x0003EDFD
	// (set) Token: 0x06000A24 RID: 2596 RVA: 0x00040C05 File Offset: 0x0003EE05
	public bool IsHit { get; private set; }

	// Token: 0x06000A25 RID: 2597 RVA: 0x00040C0E File Offset: 0x0003EE0E
	public override void Init()
	{
		base.Init();
		this.m_Rigidbody = base.GetComponent<Rigidbody>();
		this.m_OriginalPosition = base.transform.position;
		this.m_OriginalRotation = base.transform.eulerAngles;
		this.IsHit = false;
	}

	// Token: 0x06000A26 RID: 2598 RVA: 0x00040C4B File Offset: 0x0003EE4B
	public void Reset()
	{
		this.IsHit = false;
		this.m_Rigidbody.velocity = Vector3.zero;
		base.transform.position = this.m_OriginalPosition;
		base.transform.eulerAngles = this.m_OriginalRotation;
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x00040C86 File Offset: 0x0003EE86
	private void OnTriggerEnter(Collider col)
	{
		if (col.CompareTag("FairGame") && !this.IsHit)
		{
			this.IsHit = true;
			this.OnHit.Send(this);
		}
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x00040CB0 File Offset: 0x0003EEB0
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000900 RID: 2304
	private Rigidbody m_Rigidbody;

	// Token: 0x04000901 RID: 2305
	private Vector3 m_OriginalPosition;

	// Token: 0x04000902 RID: 2306
	private Vector3 m_OriginalRotation;
}
