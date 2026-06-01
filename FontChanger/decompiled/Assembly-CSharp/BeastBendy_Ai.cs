using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x0200012A RID: 298
public class BeastBendy_Ai : TMGMonoBehaviour
{
	// Token: 0x06000E35 RID: 3637 RVA: 0x00054283 File Offset: 0x00052483
	public override void Init()
	{
		base.Init();
		this.m_CharacterController = base.GetComponent<CharacterController>();
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x00054298 File Offset: 0x00052498
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_MoveToTargetTransform = GameManager.Instance.Player.transform;
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Walk.name, "Stomp", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Walk.name, "Stomp", 30);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Charge.name, "Stomp", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Charge.name, "Stomp", 15);
		DOTween.Sequence().InsertCallback(0.01f, delegate
		{
			AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Attack1.name, "DoAttack", 25);
		});
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x00054350 File Offset: 0x00052550
	public override void OnEnable()
	{
		this.m_IsIntro = true;
		for (int i = 0; i < this.m_PortalParticles.Length; i++)
		{
			ParticleSystem particleSystem = this.m_PortalParticles[i];
			ParticleSystem particleSystem2 = Object.Instantiate<ParticleSystem>(this.m_PortalParticles[i]);
			particleSystem2.transform.position = particleSystem.transform.position;
			particleSystem2.transform.eulerAngles = particleSystem.transform.eulerAngles;
			particleSystem2.Emit(15);
		}
		base.transform.rotation = this.FaceDirection(false);
		this.DoWait(1.5f, delegate
		{
			this.m_IsIntro = false;
			this.m_TrackObjectPosition = this.m_MoveToTargetTransform.position;
			base.transform.rotation = this.FaceDirection(true);
			this.m_AnimationController.SetTrigger("Roar");
			DOTween.Sequence().InsertCallback(1.9f, delegate
			{
				this.m_TrackObjectPosition = this.m_MoveToTargetTransform.position;
				base.transform.rotation = this.FaceDirection(false);
				this.m_IsCharging = true;
				this.m_TurnSpeed = 0.25f;
			});
		});
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x000543E9 File Offset: 0x000525E9
	public override void OnDisable()
	{
		this.m_IsIntro = false;
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x000543F4 File Offset: 0x000525F4
	private void Update()
	{
		if (this.m_IsIntro)
		{
			this.m_MoveDir = base.transform.forward * this.m_WalkSpeed * Time.deltaTime;
			this.m_AnimationController.SetInteger("MovementMode", 1);
		}
		if (this.m_WaitTimer <= 0f)
		{
			this.WalkAndPunch();
			if (this.m_WaitCallback != null)
			{
				Action waitCallback = this.m_WaitCallback;
				this.m_WaitTimer = 0f;
				this.m_WaitCallback = null;
				waitCallback();
				return;
			}
			if (this.m_IsCharging)
			{
				if (Physics.CheckSphere(this.m_KneeTransform.position + base.transform.forward * this.m_AttackDistance, 1f, LayerMask.GetMask(new string[] { "Player" })))
				{
					this.ApplyShake(0.25f);
					if (!this.m_HasAttackedPlayer)
					{
						this.AttackTarget(base.transform.forward * this.m_AttackDistance, this.m_AttackRadious + 0.5f, false);
						this.m_HasAttackedPlayer = true;
						return;
					}
				}
				else if (Physics.CheckSphere(this.m_KneeTransform.position + base.transform.forward * this.m_AttackDistance, 1f, this.m_ObstructionLayers))
				{
					this.m_AnimationController.SetTrigger("Dazed");
					this.m_IsCharging = false;
					if (!this.m_HasAttackedPlayer)
					{
						this.AttackTarget(base.transform.forward * this.m_AttackDistance, this.m_AttackRadious + 0.5f, false);
					}
					this.m_HasAttackedPlayer = false;
					this.ApplyShake(0.25f);
					this.DoWait(3.6f, null);
					return;
				}
			}
			else if (!Physics.Linecast(base.transform.position, this.m_MoveToTargetTransform.position, this.m_ObstructionLayers) && Vector3.Angle(base.transform.forward, this.m_MoveToTargetTransform.position - base.transform.position) < 15f && this.m_AvoidanceCooldownTime <= 0f && !this.m_IsCharging)
			{
				this.m_TrackObjectPosition = this.m_MoveToTargetTransform.position;
				base.transform.rotation = this.FaceDirection(true);
				this.m_AnimationController.SetTrigger("Roar");
				this.DoWait(1.9f, delegate
				{
					this.m_TrackObjectPosition = this.m_MoveToTargetTransform.position;
					base.transform.rotation = this.FaceDirection(false);
					this.m_IsCharging = true;
					this.m_TurnSpeed = 0.25f;
				});
				return;
			}
		}
		else
		{
			this.m_WaitTimer -= Time.deltaTime;
		}
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0005468C File Offset: 0x0005288C
	private void FixedUpdate()
	{
		if (this.m_IsCharging)
		{
			this.m_TurnSpeed -= 0.01f;
		}
		if (this.m_GravityMiultiplier < 10f)
		{
			this.m_GravityPower += Vector3.down * this.m_GravityMiultiplier * Time.deltaTime;
		}
		if (this.m_CharacterController.isGrounded && this.m_GravityPower.y <= 0f)
		{
			this.m_GravityPower.y = -10f;
		}
		if (this.m_MoveToTargetTransform)
		{
			if (this.m_AvoidanceCooldownTime <= 0f && this.m_WaitTimer <= 0f)
			{
				this.m_TrackObjectPosition = this.m_MoveToTargetTransform.position;
			}
			this.AvoidObstacle(this.m_MoveToTargetTransform.position);
		}
		if (this.m_IsIntro || this.m_WaitTimer <= 0f)
		{
			base.transform.rotation = this.FaceDirection(true);
			this.m_CharacterController.Move(this.m_MoveDir + this.m_GravityPower);
			this.m_MoveDir = Vector3.zero;
		}
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x000547B4 File Offset: 0x000529B4
	public Quaternion FaceDirection(bool isSmooth = true)
	{
		Vector3 vector = new Vector3(this.m_TrackObjectPosition.x, base.transform.position.y, this.m_TrackObjectPosition.z) - base.transform.position;
		Quaternion quaternion = ((vector == Vector3.zero) ? Quaternion.identity : Quaternion.LookRotation(vector));
		if (vector == Vector3.zero)
		{
			return Quaternion.identity;
		}
		if (!isSmooth)
		{
			return quaternion;
		}
		return Quaternion.Slerp(base.transform.rotation, quaternion, this.m_TurnSpeed * Time.deltaTime);
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x00054850 File Offset: 0x00052A50
	private void WalkAndPunch()
	{
		if (this.m_IsCharging)
		{
			this.m_MoveDir = base.transform.forward * this.m_RunSpeed * Time.deltaTime;
			this.m_AnimationController.SetInteger("MovementMode", 2);
			return;
		}
		if (Vector3.Distance(this.m_TrackObjectPosition, base.transform.position) <= 3f)
		{
			this.m_AnimationController.SetInteger("MovementMode", 0);
			return;
		}
		if (Physics.CheckSphere(this.m_KneeTransform.transform.position + Vector3.forward * 3f, 5f, this.m_AttackableLayers))
		{
			this.m_AnimationController.SetInteger("MovementMode", 0);
			this.m_AnimationController.SetTrigger("Attack_1");
			this.m_TrackObjectPosition = this.m_MoveToTargetTransform.position;
			base.transform.rotation = this.FaceDirection(false);
			this.DoWait(3f, null);
			return;
		}
		this.m_TurnSpeed = 5f;
		this.m_MoveDir = base.transform.forward * this.m_WalkSpeed * Time.deltaTime;
		this.m_AnimationController.SetInteger("MovementMode", 1);
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x0005499D File Offset: 0x00052B9D
	private void DoWait(float waitTime, Action callback = null)
	{
		if (this.m_WaitCallback == null)
		{
			this.m_WaitTimer = waitTime;
			this.m_WaitCallback = callback;
		}
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x000549B8 File Offset: 0x00052BB8
	private void AvoidObstacle(Vector3 targetPosition)
	{
		if (this.m_AvoidanceCooldownTime <= 0f)
		{
			this.m_AvoidanceLastPosition = Vector3.zero;
			bool flag = false;
			if (Physics.CheckSphere(this.m_KneeTransform.position + base.transform.forward * (this.m_AttackDistance + 2f), this.m_AttackRadious, this.m_ObstructionLayers, QueryTriggerInteraction.Ignore))
			{
				flag = true;
			}
			Debug.DrawRay(this.m_KneeTransform.position, base.transform.forward * this.m_AttackDistance, Color.white);
			if (flag)
			{
				List<Vector3> list = new List<Vector3>();
				for (int i = -1; i <= 1; i++)
				{
					for (int j = -1; j <= 1; j++)
					{
						if ((i != 0 || j != 0) && Mathf.Abs(i) != Mathf.Abs(j))
						{
							Vector3 vector = this.m_KneeTransform.position + new Vector3((float)i, 0f, (float)j).normalized * (this.m_AttackDistance + 2f);
							if (!Physics.CheckSphere(vector, 0.6f, this.m_ObstructionLayers) && !Physics.Linecast(this.m_KneeTransform.position, vector, this.m_ObstructionLayers))
							{
								list.Add(vector + new Vector3((float)i, 0f, (float)j).normalized * 10f);
								Debug.DrawLine(this.m_KneeTransform.position, vector, Color.cyan, 1f);
							}
						}
					}
				}
				float num = -1f;
				Vector3 vector2 = Vector3.zero;
				for (int k = 0; k < list.Count; k++)
				{
					float num2 = Vector3.Distance(targetPosition, list[k]);
					if (k == 0 || num2 < num)
					{
						num = num2;
						vector2 = list[k];
					}
				}
				this.m_AvoidanceLastPosition = vector2;
				this.m_AvoidanceCooldownTime = 0.5f;
			}
		}
		else
		{
			this.m_AvoidanceCooldownTime -= Time.deltaTime;
		}
		if (this.m_AvoidanceLastPosition != Vector3.zero)
		{
			this.m_TrackObjectPosition = this.m_AvoidanceLastPosition;
		}
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x00054BF4 File Offset: 0x00052DF4
	public void ApplyShake(float shakePower = 0.5f)
	{
		float num = Vector3.Distance(base.transform.position, GameManager.Instance.Player.transform.position) / this.m_CameraShakeDistance;
		num = 1f - Mathf.Clamp01(num);
		GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		GameManager.Instance.GameCamera.transform.DOKill(false);
		GameManager.Instance.GameCamera.transform.DOShakePosition(0.5f, shakePower * num, 15, 90f, false, true).OnComplete(delegate
		{
			GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		});
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x00054CB4 File Offset: 0x00052EB4
	public void AttackTarget(Vector3 _AttackPosition, float _AttackRadious = 4f, bool NoDamage = false)
	{
		Collider[] array = Physics.OverlapSphere(this.m_KneeTransform.position + _AttackPosition, _AttackRadious);
		RaycastHit raycastHit = default(RaycastHit);
		raycastHit.point = this.m_KneeTransform.position;
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			IHittable componentInParent = array[i].gameObject.GetComponentInParent<IHittable>();
			if (componentInParent != null)
			{
				raycastHit.point = array[i].transform.position - Vector3.up + (array[i].transform.position - this.m_KneeTransform.position).normalized;
				componentInParent.Hit(raycastHit, this.m_FistWeaponInfo);
			}
			if (!flag && array[i].gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				GameManager.Instance.Player.AddForce((-base.transform.right + base.transform.forward + Vector3.up * 0.5f) * 25f);
				this.ApplyShake(2f);
				flag = true;
				base.DebugLog("[Ai] - (" + base.gameObject.name + ") - Hit Player");
				if (!NoDamage)
				{
					if (!this.m_IsCharging)
					{
						for (int j = 0; j < this.m_FistWeaponInfo.Damage; j++)
						{
							GameManager.Instance.ShowHurtBorder(true);
						}
					}
					else
					{
						for (int k = 0; k < 5; k++)
						{
							GameManager.Instance.ShowHurtBorder(true);
						}
						GameManager.Instance.ShowHurtBorder(false);
					}
				}
				S13AudioManager.Instance.InvokeEvent("evt_player_hit_by_boris", 0f);
			}
		}
	}

	// Token: 0x04000C2A RID: 3114
	[Header("AI References")]
	[SerializeField]
	private Transform m_KneeTransform;

	// Token: 0x04000C2B RID: 3115
	[SerializeField]
	private LayerMask m_ObstructionLayers;

	// Token: 0x04000C2C RID: 3116
	[SerializeField]
	private Animator m_AnimationController;

	// Token: 0x04000C2D RID: 3117
	[SerializeField]
	private float m_WalkSpeed = 5f;

	// Token: 0x04000C2E RID: 3118
	[SerializeField]
	private float m_RunSpeed = 15f;

	// Token: 0x04000C2F RID: 3119
	[SerializeField]
	private float m_GravityMiultiplier;

	// Token: 0x04000C30 RID: 3120
	[SerializeField]
	private float m_CameraShakeDistance = 30f;

	// Token: 0x04000C31 RID: 3121
	[Header("Attack")]
	[SerializeField]
	private WeaponInfo m_FistWeaponInfo;

	// Token: 0x04000C32 RID: 3122
	[SerializeField]
	private LayerMask m_AttackableLayers;

	// Token: 0x04000C33 RID: 3123
	[SerializeField]
	private ParticleSystem m_dustCloud;

	// Token: 0x04000C34 RID: 3124
	[Header("Animation Clips")]
	[SerializeField]
	private AnimationClip m_Anim_Walk;

	// Token: 0x04000C35 RID: 3125
	[SerializeField]
	private AnimationClip m_Anim_Charge;

	// Token: 0x04000C36 RID: 3126
	[SerializeField]
	private AnimationClip m_Anim_Attack1;

	// Token: 0x04000C37 RID: 3127
	[SerializeField]
	private ParticleSystem[] m_PortalParticles;

	// Token: 0x04000C38 RID: 3128
	private CharacterController m_CharacterController;

	// Token: 0x04000C39 RID: 3129
	private float m_TurnSpeed = 5f;

	// Token: 0x04000C3A RID: 3130
	private float m_AttackDistance = 5f;

	// Token: 0x04000C3B RID: 3131
	private float m_AttackRadious = 2f;

	// Token: 0x04000C3C RID: 3132
	private Vector3 m_MoveDir;

	// Token: 0x04000C3D RID: 3133
	private Vector3 m_GravityPower;

	// Token: 0x04000C3E RID: 3134
	private Vector3 m_TrackObjectPosition;

	// Token: 0x04000C3F RID: 3135
	private Transform m_MoveToTargetTransform;

	// Token: 0x04000C40 RID: 3136
	protected Vector3 m_AvoidanceLastPosition;

	// Token: 0x04000C41 RID: 3137
	protected float m_AvoidanceCooldownTime;

	// Token: 0x04000C42 RID: 3138
	protected Action m_WaitCallback;

	// Token: 0x04000C43 RID: 3139
	private float m_WaitTimer;

	// Token: 0x04000C44 RID: 3140
	private bool m_HasAttackedPlayer;

	// Token: 0x04000C45 RID: 3141
	[SerializeField]
	private bool m_IsCharging;

	// Token: 0x04000C46 RID: 3142
	private bool m_IsIntro;
}
