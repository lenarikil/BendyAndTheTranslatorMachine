using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x02000192 RID: 402
public class Breakable : TMGMonoBehaviour, IHittable
{
	// Token: 0x14000084 RID: 132
	// (add) Token: 0x0600115E RID: 4446 RVA: 0x00062D5C File Offset: 0x00060F5C
	// (remove) Token: 0x0600115F RID: 4447 RVA: 0x00062D94 File Offset: 0x00060F94
	public event EventHandler OnBroken;

	// Token: 0x06001160 RID: 4448 RVA: 0x00062DCC File Offset: 0x00060FCC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Collider = base.GetComponent<Collider>();
		if (this.m_AudioClips.Count > 0)
		{
			int num = Random.Range(0, this.m_AudioClips.Count);
			this.m_BreakClip = this.m_AudioClips[num];
		}
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x00062E20 File Offset: 0x00061020
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		if (weaponInfo == null)
		{
			return;
		}
		if (this.m_AxeOnly && (weaponInfo.ImpactType == ImpactType.AXE || weaponInfo.IsBullet))
		{
			this.Destroy(hit.point);
			return;
		}
		if (!this.m_BendyCutout && !this.m_AxeOnly)
		{
			this.m_HitCount++;
			if (this.m_HitCount > -this.m_HitMax)
			{
				this.Destroy(hit.point);
			}
		}
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x00062E94 File Offset: 0x00061094
	public void Destroy(Vector3 fromPosition)
	{
		if (this.m_Collider)
		{
			this.m_Collider.enabled = false;
		}
		if (this.m_BreakClip)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_BreakClip, fromPosition, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
		this.SilentDestroy(fromPosition);
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x00062EEC File Offset: 0x000610EC
	public void SilentDestroy(Vector3 fromPosition)
	{
		Vector3 vector = fromPosition + (GameManager.Instance.GameCamera.transform.position - fromPosition).normalized;
		for (int i = 0; i < this.m_Pieces.Count; i++)
		{
			Rigidbody rigidbody = this.m_Pieces[i];
			if (rigidbody)
			{
				rigidbody.transform.SetParent(base.transform.parent);
				rigidbody.angularVelocity = Random.insideUnitSphere * Random.Range(-360f, 360f);
				rigidbody.AddExplosionForce(15f, vector, 15f, -0.25f, ForceMode.Impulse);
			}
		}
		this.OnBroken.Send(this);
		base.Dispose();
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x00062FAB File Offset: 0x000611AB
	protected override void OnDisposed()
	{
		this.OnBroken = null;
		base.OnDisposed();
	}

	// Token: 0x04001114 RID: 4372
	[SerializeField]
	private List<Rigidbody> m_Pieces;

	// Token: 0x04001115 RID: 4373
	[SerializeField]
	private List<AudioClip> m_AudioClips;

	// Token: 0x04001116 RID: 4374
	[SerializeField]
	private bool m_AxeOnly;

	// Token: 0x04001117 RID: 4375
	[SerializeField]
	private bool m_BendyCutout;

	// Token: 0x04001118 RID: 4376
	private Collider m_Collider;

	// Token: 0x04001119 RID: 4377
	private AudioClip m_BreakClip;

	// Token: 0x0400111A RID: 4378
	private int m_HitCount;

	// Token: 0x0400111B RID: 4379
	private int m_HitMax = 2;
}
