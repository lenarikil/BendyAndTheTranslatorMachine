using System;
using System.Collections.Generic;
using Ai;
using UnityEngine;

// Token: 0x0200012F RID: 303
public class BorisAiOld : BaseAiController
{
	// Token: 0x14000063 RID: 99
	// (add) Token: 0x06000E8B RID: 3723 RVA: 0x00056024 File Offset: 0x00054224
	// (remove) Token: 0x06000E8C RID: 3724 RVA: 0x0005605C File Offset: 0x0005425C
	public event EventHandler OnToolboxPlaced;

	// Token: 0x14000064 RID: 100
	// (add) Token: 0x06000E8D RID: 3725 RVA: 0x00056094 File Offset: 0x00054294
	// (remove) Token: 0x06000E8E RID: 3726 RVA: 0x000560CC File Offset: 0x000542CC
	public event EventHandler OnGetUp;

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x06000E8F RID: 3727 RVA: 0x00056101 File Offset: 0x00054301
	public Transform FlashlightHand
	{
		get
		{
			return this.m_FlashlightHand;
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x06000E90 RID: 3728 RVA: 0x00056109 File Offset: 0x00054309
	public Transform ToolboxHand
	{
		get
		{
			return this.m_ToolboxHand;
		}
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x06000E91 RID: 3729 RVA: 0x00056111 File Offset: 0x00054311
	public Transform PipeHand
	{
		get
		{
			return this.m_PipeHand;
		}
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x06000E92 RID: 3730 RVA: 0x00056119 File Offset: 0x00054319
	public Transform Mouth
	{
		get
		{
			return this.m_Mouth;
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x06000E93 RID: 3731 RVA: 0x00056121 File Offset: 0x00054321
	public Interactable Interact
	{
		get
		{
			return this.m_Interact;
		}
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x00056129 File Offset: 0x00054329
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x00056131 File Offset: 0x00054331
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_RunMode = 3;
		this.m_CharacterController.enabled = false;
		this.m_OriginWalkSpeed = this.m_WalkSpeed;
		this.m_OriginRunSpeed = this.m_RunSpeed;
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x00056164 File Offset: 0x00054364
	public override void Activate()
	{
		base.Activate();
		GameManager.Instance.AiGlobalNetwork.RemoveAi(this);
		base.StopStateMachine();
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x00056182 File Offset: 0x00054382
	protected override void Update()
	{
		if (!this.m_IsSitting)
		{
			base.Update();
		}
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x00056194 File Offset: 0x00054394
	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (this.m_Target == null || !this.m_IsLooking || this.m_IsCowering || this.m_IsInVent)
		{
			return;
		}
		float num = Vector3.Angle(base.transform.forward, this.m_Target.position - base.transform.position);
		if (Vector3.Distance(this.m_Target.position, base.transform.position) < 15f && num < 70f)
		{
			Quaternion quaternion = Quaternion.LookRotation(this.m_Target.position - this.m_Head.position) * Quaternion.Euler(this.m_HeadOffset);
			this.m_Head.rotation = Quaternion.Slerp(this.m_LastLookRotation, quaternion, 2f * Time.deltaTime);
		}
		else
		{
			Quaternion quaternion2 = Quaternion.LookRotation(this.m_HeadLookForward.forward) * Quaternion.Euler(this.m_HeadOffset);
			this.m_Head.rotation = Quaternion.Slerp(this.m_LastLookRotation, quaternion2, 2f * Time.deltaTime);
		}
		this.m_LastLookRotation = this.m_Head.rotation;
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x000562D0 File Offset: 0x000544D0
	protected override void T_UseWaypoints()
	{
		base.SetMoveDirection(Vector3.zero);
		if (this.m_IsCowering)
		{
			return;
		}
		if (this.m_WaypointMode == AiWaypointMode.Incremental && this.m_WaypointIndex >= this.m_CurrentWaypointList.Count)
		{
			if (this.m_UseRotateAtEndWaypoint && this.m_CurrentWaypointList.Count > 0)
			{
				base.transform.rotation = this.m_CurrentWaypointList[this.m_CurrentWaypointList.Count - 1].transform.rotation;
			}
			base.SetThought(AiThought.Idle);
			this.m_CurrentWaypointList.Clear();
			this.m_WaypointIndex = 0;
			this.m_IsWaypointPathing = true;
			base.SendOnWaypointComplete();
			return;
		}
		if (!this.m_UseRunForWaypoints && Vector3.Distance(base.transform.position, GameManager.Instance.Player.transform.position) < 5f)
		{
			base.SetThought(AiThought.Idle);
			return;
		}
		this.m_WaypointIndex = Mathf.Clamp(this.m_WaypointIndex, 0, this.m_CurrentWaypointList.Count);
		Transform transform = this.m_CurrentWaypointList[this.m_WaypointIndex].transform;
		if (this.m_CurrentWaypointList != null && this.m_CurrentWaypointList.Count > 0)
		{
			if (Vector3.Distance(base.transform.position, transform.position) < this.m_TimescaleDistanceIncrease)
			{
				if (this.m_WaypointMode == AiWaypointMode.Roam)
				{
					this.m_WaypointIndex = Random.Range(0, this.m_CurrentWaypointList.Count);
				}
				else if (this.m_WaypointMode == AiWaypointMode.Loop)
				{
					this.m_WaypointIndex++;
					if (this.m_WaypointIndex == this.m_CurrentWaypointList.Count)
					{
						this.m_WaypointIndex = 0;
					}
				}
				else if (this.m_WaypointMode == AiWaypointMode.PingPing)
				{
					this.m_WaypointIndex++;
					if (this.m_WaypointIndex >= this.m_CurrentWaypointList.Count)
					{
						this.m_CurrentWaypointList.Reverse();
						this.m_WaypointIndex = 0;
					}
				}
				else if (this.m_WaypointMode == AiWaypointMode.Incremental)
				{
					this.m_WaypointIndex++;
				}
			}
			this.m_TrackObjectPosition = transform.position;
			base.CheckSpeed(this.m_UseRunForWaypoints);
			this.StopLooking();
			base.SetMoveDirection(base.transform.forward);
		}
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x000564FF File Offset: 0x000546FF
	protected override void T_EnterRetreat()
	{
		base.T_EnterRetreat();
		base.SetThought(AiThought.Idle);
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x0005650E File Offset: 0x0005470E
	protected override void T_EnterIdle()
	{
		this.LookReset();
		this.m_LastLookRotation = this.m_Head.rotation;
		base.T_EnterIdle();
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x00056530 File Offset: 0x00054730
	protected override void T_Idle()
	{
		base.SetMoveDirection(Vector3.zero);
		base.SetAnimatiorMovement(0);
		if (this.m_IsCowering)
		{
			return;
		}
		if (!this.m_IsFollowing && !this.m_IsWaypointPathing)
		{
			base.T_Idle();
			return;
		}
		if (this.m_IsWaypointPathing && Vector3.Distance(base.transform.position, GameManager.Instance.Player.transform.position) > 5f)
		{
			base.SetThought(AiThought.UseWaypoints);
			return;
		}
		this.LookReset();
		this.m_TrackObjectPosition = base.transform.position + base.transform.forward * 10f;
		if (base.CurrentTarget == null)
		{
			base.SetTarget(this.TestTargetVisibility());
			return;
		}
		base.SetThought(AiThought.Follow);
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x00056600 File Offset: 0x00054800
	protected override void T_Follow()
	{
		base.SetMoveDirection(Vector3.zero);
		if (this.m_IsCowering)
		{
			return;
		}
		if (base.CurrentTarget == null)
		{
			base.SetTarget(this.TestTargetVisibility());
		}
		if (base.CurrentTarget == null)
		{
			return;
		}
		if (Vector3.Distance(base.transform.position, base.CurrentTarget.position) < this.m_AttackDistance)
		{
			base.SetThought(AiThought.Idle);
			return;
		}
		base.SolvePathMovement(base.CurrentTarget.position);
		if (base.CurrentTarget != null)
		{
			base.CheckSpeed(Vector3.Distance(base.transform.position, base.CurrentTarget.position) >= this.m_RunDistance);
		}
		this.StopLooking();
		base.SetMoveDirection(base.transform.forward);
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x000566D8 File Offset: 0x000548D8
	public void SetCower(bool active)
	{
		int num = (active ? 2 : 0);
		this.m_IsCowering = active;
		this.m_AnimationController.SetTrigger("Cower");
		this.m_AnimationController.SetInteger("AnimationMode", num);
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x00056715 File Offset: 0x00054915
	public void LookAround()
	{
		this.m_AnimationController.SetInteger("AnimationMode", 1);
		base.DoWait(this.m_LookAroundAnimTime, base.CurrentThought, delegate
		{
			this.m_AnimationController.SetInteger("AnimationMode", 0);
		});
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x00056746 File Offset: 0x00054946
	public void FollowPlayer()
	{
		this.m_IsFollowing = true;
		base.SetThought(AiThought.Follow);
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x00056756 File Offset: 0x00054956
	public void StopFollowing()
	{
		this.m_IsFollowing = false;
		base.SetThought(AiThought.Idle);
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x00056766 File Offset: 0x00054966
	public void SlowSpeeds()
	{
		this.m_WalkMode = 2;
		this.m_RunSpeed = 6f;
		this.m_WalkSpeed = 3f;
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x00056785 File Offset: 0x00054985
	public void ResetSpeeds()
	{
		this.m_WalkMode = 1;
		this.m_RunSpeed = this.m_OriginRunSpeed;
		this.m_WalkSpeed = this.m_OriginWalkSpeed;
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x000567A6 File Offset: 0x000549A6
	public void EnableInteract()
	{
		this.m_Interact.SetActive(true);
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x000567B4 File Offset: 0x000549B4
	public void EnterVent()
	{
		this.StopLooking();
		this.m_IsInVent = true;
		this.m_CharacterController.enabled = false;
		this.m_AnimationController.SetInteger("AnimationMode", 3);
		base.SetThought(AiThought.Inactive);
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x000567E8 File Offset: 0x000549E8
	public void ResetAll()
	{
		this.m_IsInVent = false;
		this.m_CharacterController.enabled = true;
		this.m_TrackObjectPosition = base.transform.position + base.transform.forward * 10f;
		base.SetMoveDirection(Vector3.zero);
		this.m_AnimationController.SetInteger("AnimationMode", 0);
		base.SetAnimatiorMovement(0);
		base.SetThought(AiThought.Idle);
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x0005685D File Offset: 0x00054A5D
	public void IsAlreadyActive()
	{
		this.m_AnimationController.SetBool("IsActive", true);
		base.SetThought(AiThought.Idle);
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x00056878 File Offset: 0x00054A78
	public void GetToolbox()
	{
		this.StopLooking();
		this.m_AnimationController.SetTrigger("GetToolbox");
		AnimationClip animationClip = null;
		for (int i = 0; i < this.m_AnimationController.runtimeAnimatorController.animationClips.Length; i++)
		{
			if (this.m_AnimationController.runtimeAnimatorController.animationClips[i].name.Contains("toolbox"))
			{
				animationClip = this.m_AnimationController.runtimeAnimatorController.animationClips[i];
			}
		}
		if (animationClip != null)
		{
			animationClip.AddEvent(this.AddEvent("GrabToolbox", 0.6666667f));
			animationClip.AddEvent(this.AddEvent("PlaceToolbox", 2.3666666f));
			animationClip.AddEvent(this.AddEvent("LookReset", 3.5f));
		}
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x0005693B File Offset: 0x00054B3B
	private AnimationEvent AddEvent(string functionName, float time)
	{
		return new AnimationEvent
		{
			functionName = functionName,
			time = time,
			objectReferenceParameter = this
		};
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x00056957 File Offset: 0x00054B57
	public void GrabToolbox()
	{
		this.m_Toolbox.SetParent(this.m_Hand);
		this.m_Toolbox.localPosition = Vector3.zero;
		this.m_Toolbox.localEulerAngles = Vector3.zero;
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x0005698C File Offset: 0x00054B8C
	public void PlaceToolbox()
	{
		this.m_Toolbox.SetParent(this.m_ToolboxParent);
		this.m_Toolbox.position = this.m_Table.position;
		this.m_Toolbox.eulerAngles = this.m_Table.eulerAngles;
		GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/CH3/SFX_CH3_borisplacetoolbox", this.m_Toolbox.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.OnToolboxPlaced.Send(this);
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x00056A06 File Offset: 0x00054C06
	public void LookReset()
	{
		if (this.m_Target != null)
		{
			this.LookAtTarget(this.m_Target);
		}
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x00056A22 File Offset: 0x00054C22
	public void ForceStand()
	{
		this.m_AnimationController.SetBool("IsActive", true);
		this.m_IsSitting = false;
		base.StartStateMachine();
		base.SetThought(AiThought.Idle);
		this.m_CharacterController.enabled = true;
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x00056A58 File Offset: 0x00054C58
	public void GetUp()
	{
		this.m_AnimationController.SetBool("IsSitting", false);
		AnimationClip animationClip = null;
		for (int i = 0; i < this.m_AnimationController.runtimeAnimatorController.animationClips.Length; i++)
		{
			if (this.m_AnimationController.runtimeAnimatorController.animationClips[i].name.Contains("getup"))
			{
				animationClip = this.m_AnimationController.runtimeAnimatorController.animationClips[i];
			}
		}
		if (animationClip != null)
		{
			animationClip.AddEvent(this.AddEvent("EnableBorisPathing", 2f));
		}
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x00056AEA File Offset: 0x00054CEA
	private void EnableBorisPathing()
	{
		this.EnableWaypointPathing();
		base.transform.position = this.m_GetUp.position;
		this.OnGetUp.Send(this);
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x00056B14 File Offset: 0x00054D14
	public void EnableWaypointPathing()
	{
		this.m_IsSitting = false;
		base.StartStateMachine();
		base.SetThought(AiThought.Idle);
		this.m_CharacterController.enabled = true;
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x00056B36 File Offset: 0x00054D36
	public void UpdateWaypointList(List<WaypointNode> waypointList, bool isRunning = false)
	{
		this.m_CurrentWaypointList.Clear();
		this.m_UseRunForWaypoints = isRunning;
		this.m_WaypointIndex = 0;
		this.m_IsWaypointPathing = true;
		this.m_CurrentWaypointList = waypointList;
		base.SetThought(AiThought.UseWaypoints);
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x00056B68 File Offset: 0x00054D68
	public void AddToWaypointList(List<WaypointNode> waypointList, bool isRunning = false)
	{
		this.m_UseRunForWaypoints = isRunning;
		this.m_IsWaypointPathing = true;
		for (int i = 0; i < waypointList.Count; i++)
		{
			this.m_CurrentWaypointList.Add(waypointList[i]);
		}
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x00056BA6 File Offset: 0x00054DA6
	protected override void CheckIfStuck(Vector3 inputPosition)
	{
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x00056BA8 File Offset: 0x00054DA8
	public void StopWaypointPathing()
	{
		this.m_IsWaypointPathing = false;
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x00056BB1 File Offset: 0x00054DB1
	public void LookAtTarget(Transform target)
	{
		this.m_IsLooking = true;
		this.m_Target = target;
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x00056BC1 File Offset: 0x00054DC1
	public void StopLooking()
	{
		this.m_IsLooking = false;
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x00056BCA File Offset: 0x00054DCA
	public void ClearTarget()
	{
		this.m_Target = null;
	}

	// Token: 0x04000C7B RID: 3195
	[Header("<< Boris Options >>")]
	[SerializeField]
	private float m_LookAroundAnimTime = 2.66f;

	// Token: 0x04000C7C RID: 3196
	[SerializeField]
	private Interactable m_Interact;

	// Token: 0x04000C7D RID: 3197
	[SerializeField]
	private Transform m_Head;

	// Token: 0x04000C7E RID: 3198
	[SerializeField]
	private Transform m_HeadLookForward;

	// Token: 0x04000C7F RID: 3199
	[SerializeField]
	private Vector3 m_HeadOffset;

	// Token: 0x04000C80 RID: 3200
	[SerializeField]
	private Transform m_ToolboxParent;

	// Token: 0x04000C81 RID: 3201
	[SerializeField]
	private Transform m_Toolbox;

	// Token: 0x04000C82 RID: 3202
	[SerializeField]
	private Transform m_Hand;

	// Token: 0x04000C83 RID: 3203
	[SerializeField]
	private Transform m_Table;

	// Token: 0x04000C84 RID: 3204
	[SerializeField]
	private Transform m_GetUp;

	// Token: 0x04000C85 RID: 3205
	[Header("Hand Holders")]
	[SerializeField]
	private Transform m_FlashlightHand;

	// Token: 0x04000C86 RID: 3206
	[SerializeField]
	private Transform m_ToolboxHand;

	// Token: 0x04000C87 RID: 3207
	[SerializeField]
	private Transform m_PipeHand;

	// Token: 0x04000C88 RID: 3208
	[Header("Mouth")]
	[SerializeField]
	private Transform m_Mouth;

	// Token: 0x04000C89 RID: 3209
	private Transform m_Target;

	// Token: 0x04000C8A RID: 3210
	private bool m_IsInVent;

	// Token: 0x04000C8B RID: 3211
	private bool m_IsLooking;

	// Token: 0x04000C8C RID: 3212
	private bool m_IsSitting = true;

	// Token: 0x04000C8D RID: 3213
	private bool m_IsWaypointPathing;

	// Token: 0x04000C8E RID: 3214
	private bool m_IsFollowing;

	// Token: 0x04000C8F RID: 3215
	private bool m_IsCowering;

	// Token: 0x04000C90 RID: 3216
	private float m_OriginWalkSpeed;

	// Token: 0x04000C91 RID: 3217
	private float m_OriginRunSpeed;

	// Token: 0x04000C92 RID: 3218
	private Quaternion m_LastLookRotation;
}
