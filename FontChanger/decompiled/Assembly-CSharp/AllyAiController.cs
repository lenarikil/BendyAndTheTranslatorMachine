using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000129 RID: 297
public class AllyAiController : BaseAiController
{
	// Token: 0x1400005F RID: 95
	// (add) Token: 0x06000E1D RID: 3613 RVA: 0x00053A28 File Offset: 0x00051C28
	// (remove) Token: 0x06000E1E RID: 3614 RVA: 0x00053A60 File Offset: 0x00051C60
	public event EventHandler OnDoorSmashed;

	// Token: 0x06000E1F RID: 3615 RVA: 0x00053A95 File Offset: 0x00051C95
	protected override void Update()
	{
		base.Update();
		if (!this.m_HasHeadTracking)
		{
			return;
		}
		this.m_AnimatedHeadPosition = this.m_HeadLookForward.forward;
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x00053AB8 File Offset: 0x00051CB8
	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (!this.m_HasHeadTracking)
		{
			return;
		}
		Transform transform = GameManager.Instance.Player.transform;
		object obj = transform && this.m_AnimationController.GetInteger("MovementMode") < 1;
		float num = 0f;
		object obj2 = obj;
		if (obj2 != null && transform)
		{
			num = Vector3.Angle(base.transform.forward, transform.position - base.transform.position);
		}
		if (obj2 != null && transform && Vector3.Distance(transform.position, base.transform.position) < 15f && num < 55f)
		{
			Quaternion quaternion = Quaternion.LookRotation(transform.position - this.m_Head.position) * Quaternion.Euler(this.m_HeadOffset);
			this.m_Head.rotation = Quaternion.Slerp(this.m_LastLookRotation, quaternion, 5f * Time.deltaTime);
		}
		else
		{
			Quaternion quaternion2 = Quaternion.LookRotation(this.m_AnimatedHeadPosition) * Quaternion.Euler(this.m_HeadOffset);
			this.m_Head.rotation = Quaternion.Slerp(this.m_LastLookRotation, quaternion2, 5f * Time.deltaTime);
		}
		this.m_LastLookRotation = this.m_Head.rotation;
	}

	// Token: 0x06000E21 RID: 3617 RVA: 0x00053C08 File Offset: 0x00051E08
	public override Transform FineNearbyTargets()
	{
		int num = Physics.OverlapSphereNonAlloc(base.transform.position, this.m_VisibilityDistance, this.fnt_NearbyEntities, this.m_TargetableEntityLayers, QueryTriggerInteraction.Ignore);
		if (num > 0)
		{
			Transform transform = null;
			float num2 = -1f;
			for (int i = 0; i < num; i++)
			{
				Transform transform2 = this.fnt_NearbyEntities[i].transform;
				float num3 = Vector3.Distance(base.transform.position, transform2.position);
				if (transform2.gameObject.tag != "Dead" && (num2 < 0f || num3 < num2) && (num == 1 || !GameManager.Instance.AiGlobalNetwork.CheckAllyTarget(transform2)))
				{
					num2 = num3;
					transform = transform2;
				}
			}
			if (transform != null)
			{
				GameManager.Instance.AiGlobalNetwork.CleanAllyTargets();
				GameManager.Instance.AiGlobalNetwork.AddAllyTarget(transform);
			}
			return transform;
		}
		return null;
	}

	// Token: 0x06000E22 RID: 3618 RVA: 0x00053CEE File Offset: 0x00051EEE
	public void SetHeadTracking(bool active)
	{
		this.m_HasHeadTracking = active;
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x00053CF8 File Offset: 0x00051EF8
	protected override void T_Idle()
	{
		if (!base.CurrentTarget || Vector3.Distance(base.transform.position, base.CurrentTarget.position) > this.m_AttackDistance)
		{
			base.SetAnimatiorMovement(0);
		}
		else if (base.WasInThought(AiThought.Follow) && base.CurrentThought == AiThought.Attack)
		{
			base.SetAnimatiorMovement(1);
		}
		base.SetMoveDirection(Vector3.zero);
		this.m_TrackObjectPosition = base.transform.position + base.transform.forward * 10f;
		if (!this.m_PassiveAi)
		{
			if (GameManager.Instance.Player != null && GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding)
			{
				base.SetThought(AiThought.Retreat);
				return;
			}
			if (!base.CurrentTarget)
			{
				base.SetTarget(this.TestTargetVisibility());
				return;
			}
			base.SetThought(AiThought.Attack);
		}
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x00053DE3 File Offset: 0x00051FE3
	protected override void T_EnterRetreat()
	{
		base.T_EnterRetreat();
		base.SetThought(AiThought.Idle);
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x00053DF2 File Offset: 0x00051FF2
	protected override void T_Attack()
	{
		if (base.CurrentTarget == GameManager.Instance.Player.transform)
		{
			base.SetThought(AiThought.Follow);
			return;
		}
		base.T_Attack();
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x00053E20 File Offset: 0x00052020
	protected override void T_Follow()
	{
		if (base.CurrentTarget == GameManager.Instance.Player.transform)
		{
			Transform transform = this.FineNearbyTargets();
			if (transform != null)
			{
				base.CurrentTarget = transform;
			}
			if (Vector3.Distance(base.transform.position, base.CurrentTarget.position) < this.m_FollowPlayerBuffer)
			{
				this.m_FollowPlayerBuffer = this.m_FollowPlayerBufferDistance + 3f;
				base.SetThought(AiThought.Idle);
				return;
			}
			this.m_FollowPlayerBuffer = this.m_FollowPlayerBufferDistance;
		}
		base.T_Follow();
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x00053EAF File Offset: 0x000520AF
	public void ForceStartIdle()
	{
		while (this.m_AnimationSettings.Count > 1)
		{
			this.m_AnimationSettings.RemoveAt(1);
		}
		base.SetAnimationTrigger("Birth");
		base.SetThought(AiThought.Idle);
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x00053EDF File Offset: 0x000520DF
	public void UpdateWaypointList(List<WaypointNode> waypointList)
	{
		this.m_CurrentWaypointList.Clear();
		this.m_WaypointIndex = 0;
		this.m_CurrentWaypointList = waypointList;
		base.SetThought(AiThought.UseWaypoints);
	}

	// Token: 0x06000E29 RID: 3625 RVA: 0x00053F04 File Offset: 0x00052104
	public override void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		if (base.CurrentThought == AiThought.Die)
		{
			return;
		}
		this.m_HitPosition = hit.point;
		if (base.CurrentThought != AiThought.Attack && this.m_TargetableEntityLayers == (this.m_TargetableEntityLayers | (1 << weaponInfo.Attacker.layer)))
		{
			if (base.CurrentTarget != null)
			{
				GameManager.Instance.AiGlobalNetwork.RemoveAllyTarget(base.CurrentTarget);
			}
			base.SetTarget(weaponInfo.Attacker.transform);
			base.SetThought(AiThought.Attack);
		}
		if (!this.m_IsInvincible)
		{
			GameObject fromPool = GameManager.Instance.PoolingManager.GetFromPool("GamePlay/Particles/InkHit");
			fromPool.transform.position = hit.point;
			fromPool.transform.localScale = Vector3.one;
			this.m_CurrentHealth -= weaponInfo.Damage;
			if (this.m_CurrentHealth <= 0)
			{
				base.SetThought(AiThought.Die);
			}
		}
	}

	// Token: 0x06000E2A RID: 3626 RVA: 0x00053FF8 File Offset: 0x000521F8
	public override void AttackTarget()
	{
		if (!base.CurrentTarget)
		{
			return;
		}
		if (base.CurrentTarget.parent)
		{
			CH5FenceDoor component = base.CurrentTarget.parent.GetComponent<CH5FenceDoor>();
			if (component)
			{
				component.Open();
				this.ExitCombat();
				base.SetTarget(GameManager.Instance.Player.transform);
				return;
			}
			CH5VaultDoor component2 = base.CurrentTarget.parent.GetComponent<CH5VaultDoor>();
			if (component2)
			{
				this.OnDoorSmashed.Send(this);
				component2.Open();
				this.ExitCombat();
				base.SetTarget(GameManager.Instance.Player.transform);
				base.gameObject.layer = LayerMask.NameToLayer("Ally");
				return;
			}
		}
		this.m_TrackObjectPosition = base.CurrentTarget.position;
		base.transform.rotation = base.FaceDirection(true, 10f);
		Vector3 vector = this.m_KneeLocation.position + base.transform.forward * (this.m_AttackDistance + 1f);
		Collider[] array = Physics.OverlapCapsule(this.m_KneeLocation.position, vector, 1f, this.m_TargetableEntityLayers);
		if (array.Length == 0)
		{
			base.SetAnimatiorMovement(0);
			return;
		}
		if (array[0].gameObject.GetComponent<IHittable>() != null)
		{
			this.m_RaycastHit.point = vector;
			array[0].gameObject.GetComponent<IHittable>().Hit(this.m_RaycastHit, this.m_WeaponInfo);
		}
	}

	// Token: 0x06000E2B RID: 3627 RVA: 0x0005417B File Offset: 0x0005237B
	protected override bool TrackingLostEvents(AiThought _repalcementThought)
	{
		if (base.CurrentTarget == GameManager.Instance.Player.transform)
		{
			this.m_CurrentPath = null;
			base.SetThought(AiThought.Idle);
			return true;
		}
		return base.TrackingLostEvents(_repalcementThought);
	}

	// Token: 0x06000E2C RID: 3628 RVA: 0x000541B0 File Offset: 0x000523B0
	public void ExitCombat()
	{
		this.m_AnimationController.SetBool("IsNotInCombat", true);
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x000541C3 File Offset: 0x000523C3
	public void EnterCombat()
	{
		this.m_AnimationController.SetBool("IsNotInCombat", false);
	}

	// Token: 0x06000E2E RID: 3630 RVA: 0x000541D6 File Offset: 0x000523D6
	public void PlayAnimation(string animation)
	{
		this.m_AnimationController.Play(animation);
	}

	// Token: 0x06000E2F RID: 3631 RVA: 0x000541E4 File Offset: 0x000523E4
	public void DoSpeak(float _Duration)
	{
		this.m_AnimationController.SetBool("IsSpeaking", true);
		DOTween.Sequence().InsertCallback(_Duration, delegate
		{
			this.m_AnimationController.SetBool("IsSpeaking", false);
		});
	}

	// Token: 0x06000E30 RID: 3632 RVA: 0x00054210 File Offset: 0x00052410
	public void SetCollider(bool active)
	{
		this.m_CharacterController.enabled = active;
		CapsuleCollider component = base.GetComponent<CapsuleCollider>();
		if (component)
		{
			component.enabled = active;
		}
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x0005423F File Offset: 0x0005243F
	public void SetTrigger(string trigger)
	{
		base.SetAnimationTrigger(trigger);
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x00054248 File Offset: 0x00052448
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000C1F RID: 3103
	private Collider[] fnt_NearbyEntities = new Collider[10];

	// Token: 0x04000C20 RID: 3104
	[SerializeField]
	private float m_FollowPlayerBufferDistance = 8f;

	// Token: 0x04000C21 RID: 3105
	[Header("Head Tracking")]
	[SerializeField]
	private bool m_HasHeadTracking;

	// Token: 0x04000C22 RID: 3106
	[SerializeField]
	private Transform m_Head;

	// Token: 0x04000C23 RID: 3107
	[SerializeField]
	private Transform m_HeadLookForward;

	// Token: 0x04000C24 RID: 3108
	[SerializeField]
	private Vector3 m_HeadOffset;

	// Token: 0x04000C25 RID: 3109
	private Quaternion m_LastLookRotation;

	// Token: 0x04000C26 RID: 3110
	private Quaternion SnapRotation;

	// Token: 0x04000C27 RID: 3111
	private Vector3 SnapPosition;

	// Token: 0x04000C28 RID: 3112
	private Vector3 m_AnimatedHeadPosition;

	// Token: 0x04000C29 RID: 3113
	private float m_FollowPlayerBuffer;
}
