using System;
using System.Collections.Generic;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020001C2 RID: 450
public class EnemyHittableObject : TMGMonoBehaviour, IHittable
{
	// Token: 0x1400009E RID: 158
	// (add) Token: 0x060013AE RID: 5038 RVA: 0x0006C524 File Offset: 0x0006A724
	// (remove) Token: 0x060013AF RID: 5039 RVA: 0x0006C55C File Offset: 0x0006A75C
	public event EventHandler OnDestroyEvent;

	// Token: 0x060013B0 RID: 5040 RVA: 0x0006C594 File Offset: 0x0006A794
	public override void Init()
	{
		base.Init();
		foreach (object obj in this.m_Broken.transform)
		{
			Rigidbody component = ((Transform)obj).GetComponent<Rigidbody>();
			if (component && !this.m_BrokenPieces.Contains(component))
			{
				this.m_BrokenPieces.Add(component);
			}
		}
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x0006C618 File Offset: 0x0006A818
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Broken.SetActive(false);
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x0006C62C File Offset: 0x0006A82C
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo)
	{
		if (weaponInfo.ImpactType != ImpactType.INSTANT_DESTROY)
		{
			return;
		}
		if (this.m_AudioProxy)
		{
			this.m_AudioSwitch = this.m_AudioProxy.GetComponentInChildren<S13Switch>();
		}
		if (this.m_AudioSwitch && this.m_Broken)
		{
			this.m_AudioSwitch.transform.SetParent(this.m_Broken.transform);
			this.m_AudioSwitch.transform.localPosition = Vector3.zero;
		}
		this.m_Active.SetActive(false);
		this.m_Broken.SetActive(true);
		this.m_Broken.transform.SetParent(null);
		for (int i = 0; i < this.m_BrokenPieces.Count; i++)
		{
			this.m_BrokenPieces[i].AddExplosionForce(20f, hit.point, 10f, 2f, ForceMode.Impulse);
		}
		if (this.m_AudioSwitch)
		{
			if (this.m_AudioSwitch.Contains("smash"))
			{
				this.m_AudioSwitch.Play("smash");
			}
			if (this.m_AudioSwitch.Contains("impact"))
			{
				this.m_AudioSwitch.Play("impact");
			}
			if (this.m_AudioSwitch.Contains("gush"))
			{
				this.m_AudioSwitch.Play("gush");
			}
		}
		this.OnDestroyEvent.Send(this);
		base.Dispose();
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x0006C797 File Offset: 0x0006A997
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400128A RID: 4746
	[Header("Objects")]
	[SerializeField]
	private GameObject m_Active;

	// Token: 0x0400128B RID: 4747
	[SerializeField]
	private GameObject m_Broken;

	// Token: 0x0400128C RID: 4748
	[SerializeField]
	private Transform m_AudioProxy;

	// Token: 0x0400128D RID: 4749
	private List<Rigidbody> m_BrokenPieces = new List<Rigidbody>();

	// Token: 0x0400128E RID: 4750
	private S13Switch m_AudioSwitch;
}
