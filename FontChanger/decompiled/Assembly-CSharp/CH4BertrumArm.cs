using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000C9 RID: 201
public class CH4BertrumArm : TMGMonoBehaviour, IHittable
{
	// Token: 0x14000028 RID: 40
	// (add) Token: 0x06000987 RID: 2439 RVA: 0x0003DBCC File Offset: 0x0003BDCC
	// (remove) Token: 0x06000988 RID: 2440 RVA: 0x0003DC04 File Offset: 0x0003BE04
	public event EventHandler OnDestroyed;

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x06000989 RID: 2441 RVA: 0x0003DC39 File Offset: 0x0003BE39
	// (set) Token: 0x0600098A RID: 2442 RVA: 0x0003DC41 File Offset: 0x0003BE41
	public bool IsActive { get; private set; }

	// Token: 0x0600098B RID: 2443 RVA: 0x0003DC4C File Offset: 0x0003BE4C
	public override void Init()
	{
		base.Init();
		this.m_Animator.logWarnings = false;
		this.m_Animator.SetInteger("ArmIndex", this.m_ArmIndex);
		this.m_Animator.SetFloat("IdleBlend", this.m_IdleBlend);
		this.m_ArmRenderer.material.SetInt("_Highlight", 0);
		this.m_ArmRenderer.material.SetInt("_Shimmer", 0);
		if (this.m_ArmIndex == 0)
		{
			AnimationEventUtil.AddAnimationEvent(ref this.m_Animator, this.m_Attack1Clip.name, "HitWorkbench", 27);
			AnimationEventUtil.AddAnimationEvent(ref this.m_Animator, this.m_Attack1Clip.name, "Vulnerable", 30);
			AnimationEventUtil.AddAnimationEvent(ref this.m_Animator, this.m_Attack2Clip.name, "Vulnerable", 30);
		}
		this.GetAllColliders(base.gameObject);
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x0003DD30 File Offset: 0x0003BF30
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AudioSwitch = this.audioSwitchLocation.GetComponentInChildren<S13Switch>();
		this.m_AxeHitClips = GameManager.Instance.GetAudioClips("Audio/SFX/Weapons/Axe/Hit/");
		for (int i = 0; i < this.m_Bolts.Count; i++)
		{
			this.m_Bolts[i].OnHit += this.HandleBoltOnHit;
		}
		for (int j = 0; j < this.m_Lights.Count; j++)
		{
			this.m_Lights[j].TurnOff();
		}
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x0003DDC4 File Offset: 0x0003BFC4
	private void HandleBoltOnHit(object sender, EventArgs e)
	{
		CH4BertrumNut ch4BertrumNut = sender as CH4BertrumNut;
		ch4BertrumNut.OnHit -= this.HandleBoltOnHit;
		if (this.m_Bolts.Contains(ch4BertrumNut))
		{
			this.m_Bolts.Remove(ch4BertrumNut);
		}
		if (this.m_Bolts.Count <= 0)
		{
			this.DoArmDeath();
			this.OnDestroyed.Send(this);
		}
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x0003DE28 File Offset: 0x0003C028
	private void GetAllColliders(GameObject g)
	{
		foreach (Collider collider in base.GetComponentsInChildren<Collider>())
		{
			if (!this.m_Colliders.Contains(collider))
			{
				this.m_Colliders.Add(collider);
			}
		}
		foreach (object obj in g.transform)
		{
			Transform transform = (Transform)obj;
			this.GetAllColliders(transform.gameObject);
		}
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x0003DEC0 File Offset: 0x0003C0C0
	private void FixedUpdate()
	{
		if (GameManager.Instance.isPaused || !this.IsActive)
		{
			return;
		}
		this.GetBlend();
		this.m_CurrentVelocity = base.transform.eulerAngles;
		this.m_IsMoving = (this.m_CurrentVelocity - this.m_LastVelocity).magnitude > 0.15f;
		this.m_LastVelocity = this.m_CurrentVelocity;
	}

	// Token: 0x06000990 RID: 2448 RVA: 0x0003DF2C File Offset: 0x0003C12C
	private void GetBlend()
	{
		if (!this.m_Animator.GetBool("Active"))
		{
			return;
		}
		float num = this.m_Animator.GetFloat("IdleBlend");
		int num2 = this.m_Animator.GetInteger("IdleBlendDirection");
		if (num >= 1f)
		{
			num2 = -1;
		}
		else if (num <= 0f)
		{
			num2 = 1;
		}
		num += Random.Range(0.001f, 0.01f) * (float)num2;
		this.m_Animator.SetFloat("IdleBlend", num);
		this.m_Animator.SetInteger("IdleBlendDirection", num2);
	}

	// Token: 0x06000991 RID: 2449 RVA: 0x0003DFBC File Offset: 0x0003C1BC
	public void Activate()
	{
		this.IsActive = true;
		this.m_Animator.SetBool("Active", true);
		Sequence sequence = DOTween.Sequence();
		float num = 0.25f;
		for (int i = 0; i < this.m_Lights.Count; i++)
		{
			LightBulbController lightBulbController = this.m_Lights[i];
			sequence.InsertCallback(num, new TweenCallback(lightBulbController.TurnOn));
			num += 0.2f;
		}
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x0003E02C File Offset: 0x0003C22C
	public void SetRandomSpeed()
	{
		this.m_Animator.speed = Random.Range(0.9f, 1.05f);
	}

	// Token: 0x06000993 RID: 2451 RVA: 0x0003E048 File Offset: 0x0003C248
	public void ResetSpeed()
	{
		this.m_Animator.speed = 1f;
	}

	// Token: 0x06000994 RID: 2452 RVA: 0x0003E05A File Offset: 0x0003C25A
	public void SetAttackArm(bool active)
	{
		this.m_Animator.SetBool("AttackingArm", active);
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x0003E06D File Offset: 0x0003C26D
	public void PlaySpinSound()
	{
		this.m_AudioSwitch.Play("spin");
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x0003E080 File Offset: 0x0003C280
	public void Attack()
	{
		this.m_Animator.SetBool("IsHurt", true);
		this.m_Animator.SetInteger("ArmAttack", 1);
		this.m_Animator.SetTrigger("Attack");
		this.m_AudioSwitch.Play("attack1");
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x0003E0D0 File Offset: 0x0003C2D0
	public void PhaseAttack()
	{
		this.m_Animator.SetBool("IsHurt", false);
		this.m_CanBeVulnerable = false;
		this.m_Animator.SetInteger("ArmAttack", 2);
		this.m_Animator.SetTrigger("Attack");
		this.m_AudioSwitch.Play("attack2");
	}

	// Token: 0x06000998 RID: 2456 RVA: 0x0003E128 File Offset: 0x0003C328
	public void AttackWorkbench()
	{
		if (this.m_HasAttackedWorkbench || this.m_ArmIndex != 1)
		{
			return;
		}
		this.m_Animator.SetInteger("ArmAttack", 1);
		this.m_Animator.SetTrigger("Attack");
		this.m_AudioSwitch.Play("attack1");
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x0003E178 File Offset: 0x0003C378
	public void HitWorkbench()
	{
		if (this.m_HasAttackedWorkbench || this.m_ArmIndex != 1)
		{
			return;
		}
		this.m_HasAttackedWorkbench = true;
		this.m_Controller.DestroyWorkbench();
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x0003E19E File Offset: 0x0003C39E
	public void MakeVulnerable()
	{
		this.m_CanBeVulnerable = true;
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x0003E1A8 File Offset: 0x0003C3A8
	public void Vulnerable()
	{
		if (!this.m_CanBeVulnerable || this.m_CanBeHit)
		{
			return;
		}
		for (int i = 0; i < this.m_Bolts.Count; i++)
		{
			this.m_Bolts[i].Enable();
		}
		this.m_CanBeHit = true;
		this.m_ArmRenderer.material.SetInt("_Highlight", 1);
		this.m_AudioSwitch.Play("hurt" + (this.m_ArmIndex + 1).ToString());
		S13AudioManager.Instance.InvokeEvent("evt_bert_arms_tired", 0f);
		this.m_Animator.ResetTrigger("Hit");
		DOTween.Sequence().InsertCallback(9f, delegate
		{
			if (!base.IsDisposed)
			{
				this.m_Animator.SetBool("IsHurt", false);
				this.m_CanBeHit = false;
				this.m_ArmRenderer.material.SetInt("_Highlight", 0);
				S13AudioManager.Instance.InvokeEvent("evt_bert_arms_restored", 0f);
				this.m_Animator.SetTrigger("Hit");
				for (int j = 0; j < this.m_Bolts.Count; j++)
				{
					this.m_Bolts[j].Disable();
				}
			}
		});
	}

	// Token: 0x0600099C RID: 2460 RVA: 0x0003E26F File Offset: 0x0003C46F
	public void Death()
	{
		this.m_Animator.SetTrigger("Dead");
	}

	// Token: 0x0600099D RID: 2461 RVA: 0x0003E284 File Offset: 0x0003C484
	private void DoArmDeath()
	{
		this.m_DeadArm.SetActive(true);
		Rigidbody[] componentsInChildren = this.m_DeadArm.GetComponentsInChildren<Rigidbody>();
		GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		GameManager.Instance.GameCamera.transform.DOKill(false);
		GameManager.Instance.GameCamera.transform.DOShakePosition(2f, 2f, 15, 90f, false, true).OnComplete(delegate
		{
			GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		});
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].transform.SetParent(null);
		}
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x0003E340 File Offset: 0x0003C540
	private void OnCollisionEnter(Collision collision)
	{
		if (this.m_CanBeHit && this.m_IsMoving)
		{
			return;
		}
		PlayerController component = collision.gameObject.GetComponent<PlayerController>();
		if (component)
		{
			for (int i = 0; i < this.m_Colliders.Count; i++)
			{
				this.m_Colliders[i].enabled = false;
			}
			Vector3 point = collision.contacts[0].point;
			point.y = component.transform.position.y;
			component.AddForce((component.transform.position - point).normalized * 35f + Vector3.up * 5f);
			GameManager.Instance.ShowHurtBorder(false);
			GameManager.Instance.GameCamera.transform.DOKill(false);
			GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
			GameManager.Instance.GameCamera.transform.DOShakePosition(1f, 1f, 15, 90f, false, true).OnComplete(delegate
			{
				GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
			});
			DOTween.Sequence().InsertCallback(1f, delegate
			{
				for (int j = 0; j < this.m_Colliders.Count; j++)
				{
					this.m_Colliders[j].enabled = true;
				}
			});
		}
	}

	// Token: 0x0600099F RID: 2463 RVA: 0x0003E4A8 File Offset: 0x0003C6A8
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		for (int i = 0; i < this.m_Bolts.Count; i++)
		{
			CH4BertrumNut ch4BertrumNut = this.m_Bolts[i];
			if (ch4BertrumNut.Collider == hit.collider)
			{
				this.m_Animator.speed = 1f;
				ch4BertrumNut.Hit(hit, weaponInfo);
				return;
			}
		}
		GameManager.Instance.AudioManager.Play(this.m_AxeHitClips[Random.Range(0, this.m_AxeHitClips.Length)], AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x060009A0 RID: 2464 RVA: 0x0003E52D File Offset: 0x0003C72D
	protected override void OnDisposed()
	{
		if (this.m_Colliders != null)
		{
			this.m_Colliders.Clear();
			this.m_Colliders = null;
		}
		this.m_AxeHitClips = null;
		this.m_AudioSwitch = null;
		base.OnDisposed();
	}

	// Token: 0x04000887 RID: 2183
	private const string ARM_ACTIVE = "Active";

	// Token: 0x04000888 RID: 2184
	private const string ARM_IDLE_BLEND = "IdleBlend";

	// Token: 0x04000889 RID: 2185
	private const string ARM_IDLE_BLEND_DIRECTION = "IdleBlendDirection";

	// Token: 0x0400088A RID: 2186
	private const string ARM_INDEX = "ArmIndex";

	// Token: 0x0400088B RID: 2187
	private const string ARM_HIT = "Hit";

	// Token: 0x0400088C RID: 2188
	private const string AUDIO_HURT = "hurt";

	// Token: 0x0400088D RID: 2189
	[SerializeField]
	private CH4BertrumController m_Controller;

	// Token: 0x0400088E RID: 2190
	[SerializeField]
	private Animator m_Animator;

	// Token: 0x0400088F RID: 2191
	[SerializeField]
	private int m_ArmIndex;

	// Token: 0x04000890 RID: 2192
	[SerializeField]
	private float m_IdleBlend;

	// Token: 0x04000891 RID: 2193
	[SerializeField]
	private Renderer m_ArmRenderer;

	// Token: 0x04000892 RID: 2194
	[SerializeField]
	private List<CH4BertrumNut> m_Bolts;

	// Token: 0x04000893 RID: 2195
	[SerializeField]
	private GameObject m_DeadArm;

	// Token: 0x04000894 RID: 2196
	[SerializeField]
	private List<ParticleSystem> m_Dead_SteamJets;

	// Token: 0x04000895 RID: 2197
	[SerializeField]
	private List<LightBulbController> m_Lights;

	// Token: 0x04000896 RID: 2198
	[SerializeField]
	private AnimationClip m_Attack1Clip;

	// Token: 0x04000897 RID: 2199
	[SerializeField]
	private AnimationClip m_Attack2Clip;

	// Token: 0x04000898 RID: 2200
	[SerializeField]
	private GameObject audioSwitchLocation;

	// Token: 0x0400089A RID: 2202
	private bool m_HasAttackedWorkbench;

	// Token: 0x0400089B RID: 2203
	private bool m_CanBeVulnerable;

	// Token: 0x0400089C RID: 2204
	private bool m_CanBeHit;

	// Token: 0x0400089D RID: 2205
	private bool m_IsMoving;

	// Token: 0x0400089E RID: 2206
	private Vector3 m_CurrentVelocity;

	// Token: 0x0400089F RID: 2207
	private Vector3 m_LastVelocity;

	// Token: 0x040008A0 RID: 2208
	private List<Collider> m_Colliders = new List<Collider>();

	// Token: 0x040008A1 RID: 2209
	private S13Switch m_AudioSwitch;

	// Token: 0x040008A2 RID: 2210
	private AudioClip[] m_AxeHitClips;
}
