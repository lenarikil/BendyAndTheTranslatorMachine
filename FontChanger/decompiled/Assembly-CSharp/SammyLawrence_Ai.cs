using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000138 RID: 312
public class SammyLawrence_Ai : BaseAiController
{
	// Token: 0x1400006C RID: 108
	// (add) Token: 0x06000F52 RID: 3922 RVA: 0x0005A48C File Offset: 0x0005868C
	// (remove) Token: 0x06000F53 RID: 3923 RVA: 0x0005A4C4 File Offset: 0x000586C4
	public event EventHandler OnBreakPlank;

	// Token: 0x1400006D RID: 109
	// (add) Token: 0x06000F54 RID: 3924 RVA: 0x0005A4FC File Offset: 0x000586FC
	// (remove) Token: 0x06000F55 RID: 3925 RVA: 0x0005A534 File Offset: 0x00058734
	public event EventHandler OnRemoveMask;

	// Token: 0x1400006E RID: 110
	// (add) Token: 0x06000F56 RID: 3926 RVA: 0x0005A56C File Offset: 0x0005876C
	// (remove) Token: 0x06000F57 RID: 3927 RVA: 0x0005A5A4 File Offset: 0x000587A4
	public event EventHandler OnGetAxe;

	// Token: 0x06000F58 RID: 3928 RVA: 0x0005A5DC File Offset: 0x000587DC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack1Clip.name, "Attack", 10);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack1Clip.name, "Attack_NoDamage", 20);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack1Clip.name, "Attack", 30);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack1Clip.name, "Attack_NoDamage", 40);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack1Clip.name, "Attack", 50);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack1Clip.name, "Attack_NoDamage", 60);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack2Clip.name, "Attack", 18);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack2Clip.name, "Attack_NoDamage", 32);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack2Clip.name, "Attack", 48);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Attack2Clip.name, "Attack_NoDamage", 62);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_DeathClip.name, "GetAxe", 980);
		this.m_BattleClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/Sammy/Battle");
		this.m_AudioSwitch = this.m_AudioProxy.GetComponentInChildren<S13AnimationSwitch>();
		if (this.m_AudioSwitch)
		{
			foreach (object obj in this.m_AudioSwitch.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.gameObject.name == "vo_sammy_attack")
				{
					this.m_SammyAttackAudio = transform.gameObject;
					this.m_SammyAttackAudio.SetActive(false);
					break;
				}
			}
		}
		this.m_PassiveAi = true;
	}

	// Token: 0x06000F59 RID: 3929 RVA: 0x0005A7E8 File Offset: 0x000589E8
	public string GetFirstAttackAnimName()
	{
		return this.m_Attack1Clip.name;
	}

	// Token: 0x06000F5A RID: 3930 RVA: 0x0005A7F5 File Offset: 0x000589F5
	public void BreakPlank()
	{
		this.OnBreakPlank.Send(this);
	}

	// Token: 0x06000F5B RID: 3931 RVA: 0x0005A803 File Offset: 0x00058A03
	protected override void T_Activate()
	{
		base.SetAnimationTrigger("Birth");
		this.SetPhysicsEnabled(false);
		base.DoWait(this.m_AwakeAnimationWaitTime, AiThought.MoveToPoint, delegate
		{
			this.SetPhysicsEnabled(true);
		});
	}

	// Token: 0x06000F5C RID: 3932 RVA: 0x0005A830 File Offset: 0x00058A30
	public void EnableAttackAudio()
	{
		this.m_SammyAttackAudio.SetActive(true);
	}

	// Token: 0x06000F5D RID: 3933 RVA: 0x0005A840 File Offset: 0x00058A40
	protected override void T_MoveToPoint()
	{
		base.SolvePathMovement(this.m_MoveToVectorPoint);
		base.CheckSpeed(this.m_UseRunForWaypoints);
		base.SetMoveDirection(base.transform.forward);
		if (Vector3.Distance(base.transform.position, this.m_MoveToVectorPoint) < this.m_DistanceToAcceptNodeReached)
		{
			this.OnMoveToPointReached();
		}
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x0005A89B File Offset: 0x00058A9B
	public void UpdateWaypointList(List<WaypointNode> waypointList)
	{
		this.m_CurrentWaypointList.Clear();
		this.m_WaypointIndex = 0;
		this.m_CurrentWaypointList = waypointList;
	}

	// Token: 0x06000F5F RID: 3935 RVA: 0x0005A8B6 File Offset: 0x00058AB6
	public override void Hit(RaycastHit hit, WeaponInfo weaponInfo)
	{
		if (this.m_PassiveAi)
		{
			return;
		}
		if (base.CurrentThought == AiThought.MoveToPoint)
		{
			base.DoWait(0f, AiThought.Idle, null);
		}
		base.Hit(hit, weaponInfo);
		this.RemoveMask();
	}

	// Token: 0x06000F60 RID: 3936 RVA: 0x0005A8E8 File Offset: 0x00058AE8
	private void RemoveMask()
	{
		if (this.m_CurrentHealth == 1 && !this.m_PassiveAi)
		{
			base.SetThought(AiThought.Idle);
			base.SetPassive(true);
			this.m_IsInvincible = true;
			this.m_CurrentHealth = 100;
			this.m_UseRunForWaypoints = true;
			this.OnRemoveMask.Send(this);
			base.SetAnimatiorMovement(0);
			base.PlayAnimation(this.m_NoMaskIdleClip.name, 3f, AiThought.UseWaypoints);
			this.m_Mask.SetActive(false);
			this.m_MaskPhys.SetActive(true);
			this.m_MaskPhys.transform.SetParent(null);
		}
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x0005A97D File Offset: 0x00058B7D
	public void SetMoveToVectorPoint(Vector3 point)
	{
		this.m_MoveToVectorPoint = point;
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x0005A986 File Offset: 0x00058B86
	protected override void OnMoveToPointReached()
	{
		base.DoWait(2f, AiThought.Idle, null);
		if (!this.m_ReadyToFight)
		{
			this.m_ReadyToFight = true;
			this.m_PassiveAi = false;
		}
	}

	// Token: 0x06000F63 RID: 3939 RVA: 0x0005A9AB File Offset: 0x00058BAB
	public void SetInactive()
	{
		base.SetThought(AiThought.Inactive);
		base.SetAnimatiorMovement(0);
		Debug.Log("INACTIVE");
	}

	// Token: 0x06000F64 RID: 3940 RVA: 0x0005A9C8 File Offset: 0x00058BC8
	public void TriggerDeath()
	{
		this.m_AnimationController.SetTrigger("Dead");
		this.m_AnimationController.transform.localScale = Vector3.one;
		this.m_CharacterController.enabled = false;
		CapsuleCollider component = base.GetComponent<CapsuleCollider>();
		if (component)
		{
			component.enabled = false;
		}
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		transform.SetParent(this.m_CameraParent);
		transform.DOLocalMove(Vector3.zero, 0.5f, false).SetEase(Ease.Linear);
		transform.DOLocalRotate(Vector3.zero, 0.5f, RotateMode.Fast).SetEase(Ease.Linear);
	}

	// Token: 0x06000F65 RID: 3941 RVA: 0x0005AA66 File Offset: 0x00058C66
	public void GetAxe()
	{
		this.OnGetAxe.Send(this);
	}

	// Token: 0x06000F66 RID: 3942 RVA: 0x0005AA74 File Offset: 0x00058C74
	private AudioClip PlayRandom()
	{
		AudioClip audioClip = this.m_BattleClips[0];
		this.m_BattleClips[0] = this.m_BattleClips[this.m_BattleClips.Length - 1];
		this.m_BattleClips[this.m_BattleClips.Length - 1] = audioClip;
		return audioClip;
	}

	// Token: 0x06000F67 RID: 3943 RVA: 0x0005AAB6 File Offset: 0x00058CB6
	protected override void T_EnterRetreat()
	{
		base.SetTarget(null);
		base.SetThought(AiThought.Idle);
	}

	// Token: 0x06000F68 RID: 3944 RVA: 0x0005AAC6 File Offset: 0x00058CC6
	protected override void OnDisposed()
	{
		this.m_BattleClips = null;
		base.OnDisposed();
	}

	// Token: 0x04000D0D RID: 3341
	[SerializeField]
	private Transform m_CameraParent;

	// Token: 0x04000D0E RID: 3342
	[SerializeField]
	private AnimationClip m_Attack1Clip;

	// Token: 0x04000D0F RID: 3343
	[SerializeField]
	private AnimationClip m_Attack2Clip;

	// Token: 0x04000D10 RID: 3344
	[SerializeField]
	private AnimationClip m_NoMaskIdleClip;

	// Token: 0x04000D11 RID: 3345
	[SerializeField]
	private AnimationClip m_DeathClip;

	// Token: 0x04000D12 RID: 3346
	[SerializeField]
	private GameObject m_Mask;

	// Token: 0x04000D13 RID: 3347
	[SerializeField]
	private GameObject m_MaskPhys;

	// Token: 0x04000D14 RID: 3348
	[SerializeField]
	private Transform m_AudioProxy;

	// Token: 0x04000D15 RID: 3349
	private S13AnimationSwitch m_AudioSwitch;

	// Token: 0x04000D16 RID: 3350
	private GameObject m_SammyAttackAudio;

	// Token: 0x04000D17 RID: 3351
	private AudioClip[] m_BattleClips;

	// Token: 0x04000D18 RID: 3352
	private AudioObject m_BattleDialogue;

	// Token: 0x04000D19 RID: 3353
	private float m_WalkPeriod;

	// Token: 0x04000D1A RID: 3354
	private bool m_ReadyToFight;
}
