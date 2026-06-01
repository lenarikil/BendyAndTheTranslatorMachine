using System;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000219 RID: 537
[RequireComponent(typeof(Rigidbody))]
public class ThrowableObject : TMGMonoBehaviour
{
	// Token: 0x140000AF RID: 175
	// (add) Token: 0x0600166D RID: 5741 RVA: 0x00078CFC File Offset: 0x00076EFC
	// (remove) Token: 0x0600166E RID: 5742 RVA: 0x00078D34 File Offset: 0x00076F34
	public event EventHandler OnHit;

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x0600166F RID: 5743 RVA: 0x00078D69 File Offset: 0x00076F69
	public WeaponInfo WeaponInfo
	{
		get
		{
			return this.m_WeaponInfo;
		}
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06001670 RID: 5744 RVA: 0x00078D71 File Offset: 0x00076F71
	public float Force
	{
		get
		{
			return this.m_Force;
		}
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x00078D79 File Offset: 0x00076F79
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.SetupComponents();
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x00078D88 File Offset: 0x00076F88
	private void FixedUpdate()
	{
		if (!this.m_RigidBody.isKinematic && this.m_RigidBody.velocity.magnitude > 50f)
		{
			base.transform.rotation = Quaternion.LookRotation(this.m_RigidBody.velocity, Vector3.up);
		}
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x00078DDC File Offset: 0x00076FDC
	public void Initialize(WeaponInfo weaponInfo, Vector3 force, bool isKinematic = false)
	{
		this.SetupComponents();
		this.m_WeaponInfo = weaponInfo;
		this.m_ThrowForce = force;
		this.m_RigidBody.isKinematic = isKinematic;
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x00078DFE File Offset: 0x00076FFE
	public void Throw()
	{
		this.m_RigidBody.velocity = this.m_ThrowForce;
	}

	// Token: 0x06001675 RID: 5749 RVA: 0x00078E11 File Offset: 0x00077011
	public void Reset(Vector3 positoion, Quaternion rotation)
	{
		base.transform.position = positoion;
		base.transform.rotation = rotation;
		this.m_RigidBody.velocity = Vector3.zero;
	}

	// Token: 0x06001676 RID: 5750 RVA: 0x00078E3B File Offset: 0x0007703B
	public void SetRespawner(ThrowWeaponRespawner respawner)
	{
		this.m_Respawner = respawner;
	}

	// Token: 0x06001677 RID: 5751 RVA: 0x00078E44 File Offset: 0x00077044
	private void SetupComponents()
	{
		this.m_RigidBody = base.GetComponent<Rigidbody>();
		this.m_AudioSwitch = base.GetComponentInChildren<S13Switch>();
		this.m_AudioSimple = base.GetComponentInChildren<S13ObjectSimple>();
	}

	// Token: 0x06001678 RID: 5752 RVA: 0x00078E6C File Offset: 0x0007706C
	private void OnCollisionEnter(Collision collision)
	{
		if (this.m_IgnoreLayers == (this.m_IgnoreLayers | (1 << collision.transform.gameObject.layer)))
		{
			return;
		}
		if (collision.relativeVelocity.magnitude > 15f && !this.m_RigidBody.isKinematic)
		{
			this.m_MyHittable = base.GetComponent<IHittable>();
			PlayerController component = collision.transform.GetComponent<PlayerController>();
			IHittable component2 = collision.transform.GetComponent<IHittable>();
			base.gameObject.layer = LayerMask.NameToLayer("SelfDefault");
			if (this.m_Sticky)
			{
				this.m_RigidBody.isKinematic = true;
			}
			Vector3 normalized = (collision.contacts[0].point - base.transform.position).normalized;
			Physics.Raycast(base.transform.position, normalized, out this.m_HitInfo, 1f);
			this.DoHitStuff(this.m_HitInfo.point);
			this.OnHit.Send(this);
			if (this.m_HitSelfOnColision && this.m_MyHittable != null)
			{
				this.m_MyHittable.Hit(this.m_HitInfo, this.m_WeaponInfo);
			}
			if (this.m_CanHitPlayer && component)
			{
				GameManager.Instance.Player.AddForce((base.transform.forward + Vector3.up * 0.5f) * 10f);
				for (int i = 0; i < this.m_WeaponInfo.Damage; i++)
				{
					GameManager.Instance.ShowHurtBorder(false);
				}
			}
			if (component2 != null)
			{
				component2.Hit(this.m_HitInfo, this.m_WeaponInfo);
				return;
			}
		}
		else if (collision.relativeVelocity.magnitude > 0f && !this.m_RigidBody.isKinematic)
		{
			this.HitPlaySoundSimple();
		}
	}

	// Token: 0x06001679 RID: 5753 RVA: 0x00079053 File Offset: 0x00077253
	public void HitPlaySound(string id)
	{
		this.m_AudioSwitch.Play(id);
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x00079061 File Offset: 0x00077261
	public void HitPlaySoundSimple()
	{
		if (this.m_AudioSimple == null)
		{
			return;
		}
		this.m_AudioSimple.Play();
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x0007907D File Offset: 0x0007727D
	public void SendOnHit()
	{
		this.OnHit.Send(this);
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x0007908B File Offset: 0x0007728B
	public virtual void DoHitStuff(Vector3 hitPosition)
	{
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x0007908D File Offset: 0x0007728D
	protected override void OnDisposed()
	{
		this.OnHit = null;
		this.m_AudioSwitch = null;
		this.m_RigidBody = null;
		base.OnDisposed();
	}

	// Token: 0x040014B4 RID: 5300
	[Header("Input")]
	[SerializeField]
	private float m_Force = 40f;

	// Token: 0x040014B5 RID: 5301
	[SerializeField]
	private WeaponInfo m_WeaponInfo;

	// Token: 0x040014B6 RID: 5302
	[Header("Properties")]
	[SerializeField]
	private LayerMask m_IgnoreLayers;

	// Token: 0x040014B7 RID: 5303
	[SerializeField]
	private bool m_Sticky;

	// Token: 0x040014B8 RID: 5304
	[SerializeField]
	private bool m_HitSelfOnColision;

	// Token: 0x040014B9 RID: 5305
	[SerializeField]
	private bool m_CanHitPlayer;

	// Token: 0x040014BA RID: 5306
	private Rigidbody m_RigidBody;

	// Token: 0x040014BB RID: 5307
	private RaycastHit m_HitInfo;

	// Token: 0x040014BC RID: 5308
	private IHittable m_MyHittable;

	// Token: 0x040014BD RID: 5309
	private S13Switch m_AudioSwitch;

	// Token: 0x040014BE RID: 5310
	private S13ObjectSimple m_AudioSimple;

	// Token: 0x040014BF RID: 5311
	private Vector3 m_ThrowForce;

	// Token: 0x040014C0 RID: 5312
	protected ThrowWeaponRespawner m_Respawner;
}
