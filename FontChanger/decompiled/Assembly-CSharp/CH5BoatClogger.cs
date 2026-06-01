using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000FF RID: 255
public class CH5BoatClogger : TMGMonoBehaviour, IHittable
{
	// Token: 0x1400003C RID: 60
	// (add) Token: 0x06000C13 RID: 3091 RVA: 0x0004CF40 File Offset: 0x0004B140
	// (remove) Token: 0x06000C14 RID: 3092 RVA: 0x0004CF78 File Offset: 0x0004B178
	public event EventHandler OnHit;

	// Token: 0x06000C15 RID: 3093 RVA: 0x0004CFAD File Offset: 0x0004B1AD
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Ink.SetActive(false);
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x0004CFC1 File Offset: 0x0004B1C1
	public void Activate()
	{
		this.m_Ink.SetActive(true);
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x0004CFD0 File Offset: 0x0004B1D0
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		this.m_Ink.SetActive(false);
		Object.Instantiate<GameObject>(this.m_ParticlePrefab, base.transform.position, base.transform.rotation).SetActive(true);
		this.OnHit.Send(this);
	}

	// Token: 0x06000C18 RID: 3096 RVA: 0x0004D01C File Offset: 0x0004B21C
	public void Reset()
	{
		this.m_Ink.SetActive(false);
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x0004D02A File Offset: 0x0004B22A
	protected override void OnDisposed()
	{
		this.OnHit = null;
		base.OnDisposed();
	}

	// Token: 0x04000ADB RID: 2779
	[SerializeField]
	private GameObject m_Ink;

	// Token: 0x04000ADC RID: 2780
	[SerializeField]
	private GameObject m_ParticlePrefab;
}
