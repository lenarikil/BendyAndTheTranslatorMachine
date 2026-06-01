using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ai
{
	// Token: 0x0200022C RID: 556
	public class BaseAiController : AiThoughtMachine, IHittable
	{
		// Token: 0x140000B3 RID: 179
		// (add) Token: 0x0600171F RID: 5919 RVA: 0x0007ADE0 File Offset: 0x00078FE0
		// (remove) Token: 0x06001720 RID: 5920 RVA: 0x0007AE18 File Offset: 0x00079018
		public event EventHandler OnWaypointComplete;

		// Token: 0x140000B4 RID: 180
		// (add) Token: 0x06001721 RID: 5921 RVA: 0x0007AE50 File Offset: 0x00079050
		// (remove) Token: 0x06001722 RID: 5922 RVA: 0x0007AE88 File Offset: 0x00079088
		public event EventHandler OnDeath;

		// Token: 0x140000B5 RID: 181
		// (add) Token: 0x06001723 RID: 5923 RVA: 0x0007AEC0 File Offset: 0x000790C0
		// (remove) Token: 0x06001724 RID: 5924 RVA: 0x0007AEF8 File Offset: 0x000790F8
		public event EventHandler OnHide;

		// Token: 0x140000B6 RID: 182
		// (add) Token: 0x06001725 RID: 5925 RVA: 0x0007AF30 File Offset: 0x00079130
		// (remove) Token: 0x06001726 RID: 5926 RVA: 0x0007AF68 File Offset: 0x00079168
		public event EventHandler OnRespawn;

		// Token: 0x140000B7 RID: 183
		// (add) Token: 0x06001727 RID: 5927 RVA: 0x0007AFA0 File Offset: 0x000791A0
		// (remove) Token: 0x06001728 RID: 5928 RVA: 0x0007AFD8 File Offset: 0x000791D8
		public event EventHandler OnDistanceActivate;

		// Token: 0x140000B8 RID: 184
		// (add) Token: 0x06001729 RID: 5929 RVA: 0x0007B010 File Offset: 0x00079210
		// (remove) Token: 0x0600172A RID: 5930 RVA: 0x0007B048 File Offset: 0x00079248
		public event EventHandler OnActivate;

		// Token: 0x140000B9 RID: 185
		// (add) Token: 0x0600172B RID: 5931 RVA: 0x0007B080 File Offset: 0x00079280
		// (remove) Token: 0x0600172C RID: 5932 RVA: 0x0007B0B8 File Offset: 0x000792B8
		public event EventHandler OnSpotted;

		// Token: 0x140000BA RID: 186
		// (add) Token: 0x0600172D RID: 5933 RVA: 0x0007B0F0 File Offset: 0x000792F0
		// (remove) Token: 0x0600172E RID: 5934 RVA: 0x0007B128 File Offset: 0x00079328
		public event EventHandler OnRetreat;

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x0007B15D File Offset: 0x0007935D
		public Animator AnimationController
		{
			get
			{
				return this.m_AnimationController;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x0007B165 File Offset: 0x00079365
		// (set) Token: 0x06001731 RID: 5937 RVA: 0x0007B16D File Offset: 0x0007936D
		public Transform CurrentTarget { get; protected set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06001732 RID: 5938 RVA: 0x0007B176 File Offset: 0x00079376
		// (set) Token: 0x06001733 RID: 5939 RVA: 0x0007B17E File Offset: 0x0007937E
		public Transform PreviousTarget { get; protected set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x0007B187 File Offset: 0x00079387
		// (set) Token: 0x06001735 RID: 5941 RVA: 0x0007B18F File Offset: 0x0007938F
		public Vector3 OriginPosition { get; protected set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x0007B198 File Offset: 0x00079398
		public bool isGrounded
		{
			get
			{
				return this.m_CharacterController.isGrounded;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x0007B1A5 File Offset: 0x000793A5
		// (set) Token: 0x06001738 RID: 5944 RVA: 0x0007B1AD File Offset: 0x000793AD
		public GameObject Attacker { get; private set; }

		// Token: 0x06001739 RID: 5945 RVA: 0x0007B1B8 File Offset: 0x000793B8
		public override void Init()
		{
			base.Init();
			this.m_CharacterController = base.GetComponent<CharacterController>();
			this.m_SightMask = 1 << LayerMask.NameToLayer("Default");
			this.m_AnimationController.logWarnings = false;
			this.m_WeaponInfo = new WeaponInfo();
			this.m_WeaponInfo.Attacker = base.gameObject;
			this.m_WeaponInfo.Damage = (int)this.m_AttackPower;
			this.m_RaycastHit = default(RaycastHit);
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x0007B238 File Offset: 0x00079438
		public override void InitOnComplete()
		{
			base.InitOnComplete();
			this.m_HitAudio = GameManager.Instance.GetAudioClips("Audio/SFX/Weapons/HitEnemy/");
			this.m_AnimationController.gameObject.AddComponent<AnimationEventController>().Init(this);
			for (int i = 0; i < this.m_AnimationSettings.Count; i++)
			{
				BaseAiController.AnimationSettings animationSettings = this.m_AnimationSettings[i];
				AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, animationSettings.Clip.name, "AttackTarget", animationSettings.Frame);
			}
			if (this.m_RagdollParent)
			{
				Ragdoll[] componentsInChildren = this.m_RagdollParent.GetComponentsInChildren<Ragdoll>();
				this.m_Ragdolls = new List<Ragdoll>();
				foreach (Ragdoll ragdoll in componentsInChildren)
				{
					ragdoll.Initialize();
					this.m_Ragdolls.Add(ragdoll);
				}
			}
			base.SetThought(this.m_StartingThought);
			this.m_TrackObjectPosition = base.transform.position + base.transform.forward * 10f;
			this.Activate();
		}

		// Token: 0x0600173B RID: 5947 RVA: 0x0007B342 File Offset: 0x00079542
		public override void Activate()
		{
			base.Activate();
			this.m_CurrentHealth = this.m_Health;
			this.SetAnimatiorMovement(0);
			GameManager.Instance.AiGlobalNetwork.AddAi(this);
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x0007B370 File Offset: 0x00079570
		protected override void T_EnterDie()
		{
			base.T_EnterDie();
			this.SetTarget(null);
			base.tag = "Dead";
			this.SetMoveDirection(Vector3.zero);
			this.m_CharacterController.enabled = false;
			CapsuleCollider component = base.GetComponent<CapsuleCollider>();
			if (component)
			{
				component.enabled = false;
			}
			if (this.m_RagdollParent)
			{
				this.m_AnimationController.enabled = false;
				for (int i = 0; i < this.m_Ragdolls.Count; i++)
				{
					Ragdoll ragdoll = this.m_Ragdolls[i];
					Vector3 vector = this.m_HitPosition + new Vector3(0f, -0.5f, 0f);
					ragdoll.Activate(50f, vector, 10f, -1f);
				}
			}
			else
			{
				this.SetAnimationTrigger("Dead");
			}
			if (this.m_InkDeathEffect != null && this.m_InkDeathEffect.Count > 0)
			{
				BaseAiController.InkDeathEffect inkDeathEffect = this.m_InkDeathEffect[0];
				if (inkDeathEffect.InkExplosion)
				{
					inkDeathEffect.InkExplosion.OnExplode += this.HandleDeathOnComplete;
				}
				for (int j = 0; j < this.m_InkDeathEffect.Count; j++)
				{
					BaseAiController.InkDeathEffect inkDeathEffect2 = this.m_InkDeathEffect[j];
					if (inkDeathEffect2.InkExplosion)
					{
						inkDeathEffect2.InkExplosion.Activate(inkDeathEffect2.Renderer, 2f, 2f);
					}
				}
			}
		}

		// Token: 0x0600173D RID: 5949 RVA: 0x0007B4E1 File Offset: 0x000796E1
		protected virtual void HandleDeathOnComplete(object sender, EventArgs e)
		{
			(sender as InkExplosionEffect).OnExplode -= this.HandleDeathOnComplete;
			base.Dispose();
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x0007B504 File Offset: 0x00079704
		protected override void T_Wait()
		{
			base.T_Wait();
			this.SetMoveDirection(Vector3.zero);
			this.SetAnimatiorMovement(0);
			if (this.m_WaitTimer <= 0f)
			{
				if (this.m_WaitCallback != null)
				{
					this.m_WaitCallback();
				}
				base.SetThought(this.m_NextThought);
			}
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x0007B558 File Offset: 0x00079758
		protected override void T_DistanceActivation()
		{
			Vector3 position = GameManager.Instance.Player.transform.position;
			if (Vector3.Distance(base.transform.position, position) < this.m_ActivationDistance && !Physics.Linecast(this.m_EyeLocation.position, position, this.m_SightMask))
			{
				base.SetThought(AiThought.Activate);
				this.SetTarget(GameManager.Instance.Player.transform);
			}
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x0007B5CD File Offset: 0x000797CD
		protected override void T_Activate()
		{
			this.SetAnimationTrigger("Birth");
			this.SetPhysicsEnabled(false);
			this.DoWait(this.m_AwakeAnimationWaitTime, AiThought.Idle, null);
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x0007B5F0 File Offset: 0x000797F0
		protected override void T_Idle()
		{
			if (!this.CheckPhysicsEnabled())
			{
				this.SetPhysicsEnabled(true);
			}
			if (!this.CurrentTarget || Vector3.Distance(base.transform.position, this.CurrentTarget.position) > this.m_AttackDistance)
			{
				this.SetAnimatiorMovement(0);
			}
			else if (base.WasInThought(AiThought.Follow) && base.CurrentThought == AiThought.Attack)
			{
				this.SetAnimatiorMovement(1);
			}
			this.SetMoveDirection(Vector3.zero);
			this.m_TrackObjectPosition = base.transform.position + base.transform.forward * 10f;
			if (!this.m_PassiveAi)
			{
				if (GameManager.Instance.Player != null && GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding)
				{
					base.SetThought(AiThought.Retreat);
					return;
				}
				if (!this.CurrentTarget)
				{
					this.SetTarget(this.TestTargetVisibility());
					return;
				}
				base.SetThought(AiThought.Attack);
			}
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x0007B6EA File Offset: 0x000798EA
		protected override void T_EnterAttack()
		{
			base.T_EnterAttack();
			this.m_WaypointIndex = 0;
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x0007B6FC File Offset: 0x000798FC
		protected override void T_Attack()
		{
			if (!this.CurrentTarget || this.m_PassiveAi)
			{
				base.SetThought(AiThought.Idle);
				return;
			}
			if (this.CurrentTarget.tag == "Dead")
			{
				this.CurrentTarget = null;
				base.SetThought(AiThought.Idle);
				return;
			}
			if (this.CurrentTarget == GameManager.Instance.Player.transform && GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding)
			{
				base.SetThought(AiThought.Retreat);
				return;
			}
			if (this.m_AvoidanceCooldownTime <= 0f)
			{
				this.m_TrackObjectPosition = this.CurrentTarget.position;
			}
			if (Vector3.Angle(base.transform.forward, new Vector3(this.CurrentTarget.position.x, base.transform.position.y, this.CurrentTarget.position.z) - base.transform.position) > 40f)
			{
				base.SetThought(AiThought.Follow);
				return;
			}
			if (Vector3.Distance(base.transform.position, this.CurrentTarget.position) < this.m_AttackDistanceBuffer && !Physics.Linecast(this.m_KneeLocation.position, this.OffsetTargetPosition(), this.m_ObstructionLayers))
			{
				int num = Random.Range(0, this.m_AnimationSettings.Count);
				float length = this.m_AnimationSettings[num].Clip.length;
				this.m_AttackDistanceBuffer = this.m_AttackDistance;
				base.transform.rotation = this.FaceDirection(true, 1f);
				this.DoWait(length + 0.25f, AiThought.Idle, null);
				this.StartAttack(num);
				return;
			}
			base.SetThought(AiThought.Follow);
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x0007B8B8 File Offset: 0x00079AB8
		public virtual void SetVectorPoint(Vector3 point)
		{
			this.m_MoveToVectorPoint = point;
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x0007B8C4 File Offset: 0x00079AC4
		protected override void T_MoveToPoint()
		{
			this.SolvePathMovement(this.m_MoveToVectorPoint);
			this.CheckSpeed(this.m_UseRunForWaypoints);
			this.SetMoveDirection(base.transform.forward);
			if (Vector3.Distance(base.transform.position, this.m_MoveToVectorPoint) < this.m_DistanceToAcceptNodeReached)
			{
				this.OnMoveToPointReached();
			}
			if (!this.m_PassiveAi)
			{
				if (!this.CurrentTarget)
				{
					this.SetTarget(this.TestTargetVisibility());
					return;
				}
				base.SetThought(AiThought.Attack);
			}
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x0007B948 File Offset: 0x00079B48
		protected virtual void OnMoveToPointReached()
		{
			base.SetThought(base.PreviousThought);
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x0007B956 File Offset: 0x00079B56
		protected override void T_EnterUseWaypoints()
		{
			base.T_EnterUseWaypoints();
			this.CurrentTarget = null;
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x0007B968 File Offset: 0x00079B68
		protected override void T_UseWaypoints()
		{
			if (this.m_WaypointMode == AiWaypointMode.None)
			{
				base.SetThought(AiThought.Idle);
				return;
			}
			if (this.m_WaypointMode == AiWaypointMode.Incremental && this.m_WaypointIndex >= this.m_CurrentWaypointList.Count)
			{
				if (this.m_UseRotateAtEndWaypoint && this.m_CurrentWaypointList.Count > 0)
				{
					Transform transform = this.m_CurrentWaypointList[this.m_CurrentWaypointList.Count - 1].transform;
					this.m_TrackObjectPosition = transform.position + transform.forward;
					Quaternion quaternion = Quaternion.LookRotation(transform.forward);
					base.transform.rotation = quaternion;
				}
				base.SetThought(AiThought.Idle);
				this.SendOnWaypointComplete();
				return;
			}
			this.SetMoveDirection(Vector3.zero);
			Transform transform2 = null;
			this.m_WaypointIndex = Mathf.Clamp(this.m_WaypointIndex, 0, this.m_CurrentWaypointList.Count);
			Vector3 vector = Vector3.zero;
			if (this.m_CurrentWaypointList != null && this.m_CurrentWaypointList.Count > 0)
			{
				transform2 = this.m_CurrentWaypointList[this.m_WaypointIndex].transform;
				if (Vector3.Distance(base.transform.position, transform2.position) < this.m_TimescaleDistanceIncrease)
				{
					if (this.m_WaypointMode == AiWaypointMode.Roam)
					{
						this.m_WaypointIndex = Random.Range(0, this.m_CurrentWaypointList.Count);
					}
					else if (this.m_WaypointMode == AiWaypointMode.Loop)
					{
						this.m_WaypointIndex++;
						if (this.m_WaypointIndex >= this.m_CurrentWaypointList.Count)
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
			}
			if (this.m_WaypointMode == AiWaypointMode.Follow_Ai)
			{
				if (this.m_CurrentAiToFollow)
				{
					if (this.AiToFollow_Offset == Vector3.zero)
					{
						this.AiToFollow_Offset = new Vector3((float)Random.Range(-1, 2), 0f, (float)Random.Range(-1, 1));
						if (this.AiToFollow_Offset.x == 0f && this.AiToFollow_Offset.z == 0f)
						{
							this.AiToFollow_Offset.z = -1f;
						}
						this.AiToFollow_Offset *= 4f;
					}
					transform2 = this.m_CurrentAiToFollow.transform;
					vector = this.m_CurrentAiToFollow.transform.TransformDirection(this.AiToFollow_Offset);
				}
				else
				{
					this.m_WaypointMode = AiWaypointMode.Roam;
				}
			}
			if (transform2)
			{
				this.CheckSpeed(this.m_UseRunForWaypoints);
				if (!this.SolvePathMovement(transform2.position + vector))
				{
					if (Vector3.Distance(base.transform.position, transform2.position) < this.m_TimescaleDistanceIncrease)
					{
						this.SetMoveDirection(Vector3.zero);
						this.m_WaypointIndex++;
					}
				}
				else if (this.m_CurrentPath != null && this.m_CurrentPath.Count > 0)
				{
					this.SetMoveDirection(base.transform.forward);
				}
				else
				{
					this.SetMoveDirection(base.transform.forward);
					this.SolvePathMovement(transform2.position);
				}
			}
			else if (this.CurrentTarget)
			{
				this.SolvePathMovement(this.OffsetTargetPosition());
				this.SetMoveDirection(base.transform.forward);
			}
			else
			{
				base.SetThought(AiThought.Idle);
			}
			if (!this.m_PassiveAi)
			{
				if (!this.CurrentTarget)
				{
					this.SetTarget(this.TestTargetVisibility());
					return;
				}
				base.SetThought(AiThought.Attack);
			}
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x0007BD17 File Offset: 0x00079F17
		protected override void T_EnterFollow()
		{
			base.T_EnterFollow();
			if (this.CurrentTarget && !this.m_PassiveAi)
			{
				this.SolvePathMovement(this.OffsetTargetPosition());
			}
			this.m_AttackDistanceBuffer = this.m_AttackDistance;
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x0007BD50 File Offset: 0x00079F50
		protected override void T_Follow()
		{
			this.SetMoveDirection(Vector3.zero);
			if (this.CurrentTarget == GameManager.Instance.Player.transform && GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding)
			{
				base.SetThought(AiThought.UseWaypoints);
				return;
			}
			if (this.TestLoseTracking())
			{
				return;
			}
			if (Vector3.Distance(base.transform.position, this.CurrentTarget.position) < this.m_AttackDistanceBuffer)
			{
				this.m_AttackDistanceBuffer = this.m_AttackDistance + 8f;
				if (!Physics.Linecast(this.m_KneeLocation.position, this.OffsetTargetPosition(), this.m_ObstructionLayers))
				{
					base.SetThought(AiThought.Idle);
					return;
				}
			}
			else
			{
				this.m_AttackDistanceBuffer = this.m_AttackDistance;
			}
			if (!Physics.Linecast(this.m_KneeLocation.position, this.OffsetTargetPosition(), this.m_ObstructionLayers))
			{
				Debug.DrawLine(this.m_KneeLocation.position, this.CurrentTarget.position);
				this.m_CurrentPath = null;
				if (this.m_AvoidanceCooldownTime > 0f)
				{
					this.m_TrackObjectPosition = this.CurrentTarget.position;
				}
			}
			else
			{
				this.SolvePathMovement(this.OffsetTargetPosition());
				if (this.TestLoseTracking())
				{
					return;
				}
			}
			this.CheckSpeed(Vector3.Distance(base.transform.position, this.CurrentTarget.position) >= this.m_RunDistanceBuffer);
			this.SetMoveDirection(base.transform.forward);
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x0007BECC File Offset: 0x0007A0CC
		protected virtual void FixedUpdate()
		{
			if (base.IsDisposed || GameManager.Instance.isPaused)
			{
				return;
			}
			if (!base.IsActive || base.IsInThought(AiThought.Die) || base.IsInThought(AiThought.Inactive) || base.IsInThought(AiThought.DistanceActivation) || base.IsInThought(AiThought.Activate) || base.IsInThought(AiThought.Wait))
			{
				return;
			}
			if (this.m_EnableAvoidance)
			{
				this.AvoidObstacle(this.m_TrackObjectPosition);
				this.CheckIfStuck(this.m_TrackObjectPosition);
				if (Vector3.Distance(base.transform.position, this.m_TrackObjectPosition) < 0.5f)
				{
					this.SetAnimatiorMovement(0);
					this.m_MoveDir = Vector3.zero;
				}
			}
			this.CheckGrounding();
			this.Move();
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x0007BF84 File Offset: 0x0007A184
		protected virtual void Update()
		{
			if (base.IsDisposed || GameManager.Instance.isPaused)
			{
				return;
			}
			if (!base.IsActive || base.IsInThought(AiThought.Die) || base.IsInThought(AiThought.Inactive) || base.IsInThought(AiThought.DistanceActivation) || base.IsInThought(AiThought.Activate))
			{
				return;
			}
			if (base.IsInThought(AiThought.Wait))
			{
				this.m_WaitTimer -= Time.deltaTime;
				base.transform.rotation = this.FaceDirection(true, 1f);
				return;
			}
			base.transform.rotation = this.FaceDirection(true, 1f);
			this.m_TimescaleDistanceIncrease = Mathf.Clamp(Time.unscaledDeltaTime / 0.016f / 2f, 1f, 3f);
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x0007C045 File Offset: 0x0007A245
		protected virtual void LateUpdate()
		{
			if (!base.IsDisposed)
			{
				bool isPaused = GameManager.Instance.isPaused;
			}
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x0007C05C File Offset: 0x0007A25C
		public virtual void SetPhysicsEnabled(bool AllowPhysics)
		{
			this.m_CharacterController.enabled = AllowPhysics;
			CapsuleCollider component = base.GetComponent<CapsuleCollider>();
			if (component)
			{
				component.enabled = AllowPhysics;
			}
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x0007C08C File Offset: 0x0007A28C
		private bool CheckPhysicsEnabled()
		{
			if (this.m_CharacterController != null)
			{
				CapsuleCollider component = base.GetComponent<CapsuleCollider>();
				return component != null && this.m_CharacterController.enabled && component.enabled;
			}
			return false;
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0007C0D0 File Offset: 0x0007A2D0
		private void CheckGrounding()
		{
			if (this.isGrounded && !this.m_PreviouslyGrounded)
			{
				this.m_MoveDir.y = 0f;
			}
			if (!this.isGrounded && this.m_PreviouslyGrounded)
			{
				this.m_MoveDir.y = 0f;
			}
			this.m_PreviouslyGrounded = this.isGrounded;
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x0007C12C File Offset: 0x0007A32C
		public virtual void Move()
		{
			if (this.isGrounded)
			{
				this.m_MoveDir.y = -10f;
			}
			else if (this.m_EnableGravity)
			{
				this.m_MoveDir += Physics.gravity * this.m_GravityMultiplier * Time.fixedDeltaTime;
			}
			if (this.m_CharacterController.enabled)
			{
				this.m_CollisionFlags = this.m_CharacterController.Move(this.m_MoveDir * Time.fixedDeltaTime);
			}
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x0007C1B4 File Offset: 0x0007A3B4
		public Quaternion FaceDirection(bool isSmooth = true, float speedModifier = 1f)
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
			return Quaternion.Slerp(base.transform.rotation, quaternion, this.m_CurrentTurnRate * speedModifier * Time.deltaTime);
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x0007C24F File Offset: 0x0007A44F
		public Quaternion ForceFaceDirection()
		{
			this.m_TrackObjectPosition = this.CurrentTarget.position;
			return this.FaceDirection(false, 1f);
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x0007C26E File Offset: 0x0007A46E
		public void PlayAnimation(string _AnimationName, float _waitTime, AiThought _followupThought)
		{
			this.m_AnimationController.Play(_AnimationName);
			base.SetThought(AiThought.PlaySingleAnimation);
			this.DoWait(_waitTime, _followupThought, null);
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x0007C28D File Offset: 0x0007A48D
		protected bool SolvePathMovement(Vector3 targetPosition)
		{
			return this.CheckPath(targetPosition);
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x0007C298 File Offset: 0x0007A498
		private bool CheckPath(Vector3 targetPosition)
		{
			if (this.m_AvoidanceCooldownTime > 0f)
			{
				return true;
			}
			Vector3 position = base.transform.position;
			position.y += 1f;
			Vector3 vector = targetPosition;
			vector.y += 1f;
			if (Vector3.Distance(base.transform.position, targetPosition) > this.m_UseNodePathDistance)
			{
				return this.GetPath(targetPosition, false);
			}
			RaycastHit raycastHit;
			if (Physics.Linecast(position, vector, out raycastHit, this.m_ObstructionLayers, QueryTriggerInteraction.Ignore))
			{
				return this.GetPath(targetPosition, false);
			}
			this.m_CurrentPath = null;
			this.m_TrackObjectPosition = targetPosition;
			return true;
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x0007C334 File Offset: 0x0007A534
		private bool GetPath(Vector3 targetPosition, bool TrackingLostValidationCheck = false)
		{
			if (this.m_CurrentPath == null || Vector3.Distance(this.m_PlayerLastCheckedPosition, targetPosition) > this.m_PlayerMoveDistanceBeforeRepathing)
			{
				this.m_CurrentPath = GameManager.Instance.AiGlobalNetwork.SolvePath(base.transform.position, targetPosition);
				if (this.m_CurrentPath == null || this.m_CurrentPath.Count == 0)
				{
					if (!this.m_PassiveAi && base.CurrentThought == AiThought.Follow && !TrackingLostValidationCheck)
					{
						this.TestLoseTracking();
					}
					this.m_LastEndNode = null;
					return false;
				}
				this.m_LastEndNode = this.m_CurrentPath[this.m_CurrentPath.Count - 1];
				if (this.m_CurrentPath != null && this.m_CurrentPath.Count > 1)
				{
					this.m_CurrentPath.RemoveAt(0);
				}
				this.m_PlayerLastCheckedPosition = targetPosition;
			}
			if (this.m_CurrentPath != null && this.m_CurrentPath.Count > 0 && Vector3.Distance(base.transform.position, this.m_CurrentPath[0].Position) < this.m_DistanceToAcceptNodeReached)
			{
				if (this.m_CurrentPath.Count > 0)
				{
					this.m_CurrentPath.RemoveAt(0);
				}
				else
				{
					this.m_CurrentPath = null;
				}
			}
			if (this.m_CurrentPath != null && this.m_CurrentPath.Count > 0)
			{
				this.m_TrackObjectPosition = this.m_CurrentPath[0].Position;
			}
			return true;
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x0007C491 File Offset: 0x0007A691
		public PathfinderNode GetCurrentEndNode()
		{
			return this.m_LastEndNode;
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x0007C49C File Offset: 0x0007A69C
		private void AvoidObstacle(Vector3 targetPosition)
		{
			if (this.m_AvoidanceCooldownTime <= 0f)
			{
				this.m_AvoidanceLastPosition = Vector3.zero;
				bool flag = false;
				if (Physics.CheckSphere(this.m_KneeLocation.position + base.transform.forward * 1.5f, 0.4f, this.m_ObstructionLayers, QueryTriggerInteraction.Ignore))
				{
					flag = true;
				}
				if (flag)
				{
					List<Vector3> list = new List<Vector3>();
					Debug.DrawRay(this.m_KneeLocation.position, base.transform.forward * 1.5f, Color.yellow, 2f);
					if (Vector3.Distance(base.transform.position, this.m_TrackObjectPosition) > 20f)
					{
						this.m_CurrentPath = null;
					}
					for (int i = -1; i <= 1; i++)
					{
						for (int j = -1; j <= 1; j++)
						{
							if ((i != 0 || j != 0) && Mathf.Abs(i) != Mathf.Abs(j))
							{
								Vector3 vector = this.m_KneeLocation.position + new Vector3((float)i, 0f, (float)j).normalized * 1.7f;
								if (!Physics.CheckSphere(vector, 0.6f, this.m_ObstructionLayers) && !Physics.Linecast(this.m_KneeLocation.position, vector, this.m_ObstructionLayers))
								{
									list.Add(vector + new Vector3((float)i, 0f, (float)j).normalized * 10f);
									Debug.DrawLine(this.m_KneeLocation.position, vector, Color.cyan, 1f);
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

		// Token: 0x0600175A RID: 5978 RVA: 0x0007C6F4 File Offset: 0x0007A8F4
		public virtual Transform FineNearbyTargets()
		{
			int num = Physics.OverlapSphereNonAlloc(base.transform.position, this.m_VisibilityDistance, this.fnt_NearbyEntities, this.m_TargetableEntityLayers);
			if (num > 0)
			{
				Transform transform = null;
				float num2 = -1f;
				for (int i = 0; i < num; i++)
				{
					Transform transform2 = this.fnt_NearbyEntities[i].transform;
					float num3 = Vector3.Distance(base.transform.position, transform2.position);
					if (transform2.gameObject.tag != "Dead" && (num2 < 0f || num3 < num2))
					{
						num2 = num3;
						transform = transform2;
					}
				}
				return transform;
			}
			return null;
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x0007C797 File Offset: 0x0007A997
		public virtual Vector3 OffsetTargetPosition()
		{
			return this.CurrentTarget.position + this.m_RaiseFromGroundOffset;
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x0007C7B0 File Offset: 0x0007A9B0
		public virtual Transform TestTargetVisibility()
		{
			Transform transform = this.FineNearbyTargets();
			if (transform && (Vector3.Angle(base.transform.forward, transform.position - base.transform.position) < this.m_TargetVisibilityAngle || Vector3.Distance(transform.position, base.transform.position) < 10f) && !Physics.Linecast(this.m_EyeLocation.position, transform.position + this.m_RaiseFromGroundOffset, this.m_SightMask))
			{
				if (!this.CurrentTarget && this.m_EnableSpottedAnimation)
				{
					this.DoWait(this.m_SpottedAnimationWaitTime, AiThought.Follow, null);
					this.m_TrackObjectPosition = transform.position;
					this.SendOnSpotted();
					this.SetAnimationTrigger("EnemySpotted");
				}
				return transform;
			}
			return null;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x0007C88B File Offset: 0x0007AA8B
		public void ForceOnSpotted()
		{
			this.SendOnSpotted();
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x0007C894 File Offset: 0x0007AA94
		public virtual void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
		{
			if (base.CurrentThought == AiThought.Die)
			{
				return;
			}
			this.m_HitPosition = hit.point;
			if (base.CurrentThought != AiThought.Attack && this.m_TargetableEntityLayers == (this.m_TargetableEntityLayers | (1 << weaponInfo.Attacker.layer)))
			{
				this.SetTarget(weaponInfo.Attacker.transform);
				base.SetThought(AiThought.Attack);
			}
			if (!this.m_IsInvincible)
			{
				this.PlayAudio(ref this.m_HitAudio, false);
				GameObject fromPool = GameManager.Instance.PoolingManager.GetFromPool("GamePlay/Particles/InkHit");
				fromPool.transform.position = hit.point;
				fromPool.transform.localScale = Vector3.one;
				this.m_CurrentHealth -= weaponInfo.Damage;
				if (this.m_CurrentHealth <= 0)
				{
					if (weaponInfo != null)
					{
						this.Attacker = weaponInfo.Attacker;
					}
					base.SetThought(AiThought.Die);
				}
			}
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x0007C981 File Offset: 0x0007AB81
		public void Reset()
		{
			this.SetAnimationTrigger("Respawn");
			base.SetThought(this.m_StartingThought);
			this.m_CharacterController.enabled = true;
			this.m_CurrentHealth = this.m_Health;
			this.SetTarget(null);
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x0007C9B9 File Offset: 0x0007ABB9
		public void SetPassive(bool IsPassive)
		{
			this.m_PassiveAi = IsPassive;
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x0007C9C2 File Offset: 0x0007ABC2
		protected void StartAttack(int attackNumber)
		{
			this.SetMoveDirection(Vector3.zero);
			this.SetAnimatiorAttack(attackNumber + 1);
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x0007C9D8 File Offset: 0x0007ABD8
		public virtual void AttackTarget()
		{
			if (!this.CurrentTarget)
			{
				return;
			}
			this.m_TrackObjectPosition = this.CurrentTarget.position;
			base.transform.rotation = this.FaceDirection(true, 10f);
			Vector3 vector = this.m_KneeLocation.position + base.transform.forward * (this.m_AttackDistance + 1f);
			Collider[] array = Physics.OverlapCapsule(this.m_KneeLocation.position, vector, 1f, this.m_TargetableEntityLayers);
			if (array.Length == 0)
			{
				this.SetAnimatiorMovement(0);
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].gameObject.layer == LayerMask.NameToLayer("Player"))
				{
					int num = 0;
					while ((float)num < this.m_AttackPower)
					{
						GameManager.Instance.ShowHurtBorder(false);
						num++;
					}
				}
				if (array[i].gameObject.GetComponent<IHittable>() != null)
				{
					this.m_RaycastHit.point = vector;
					array[i].gameObject.GetComponent<IHittable>().Hit(this.m_RaycastHit, this.m_WeaponInfo);
				}
			}
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x0007CAF4 File Offset: 0x0007ACF4
		protected bool TestLoseTracking()
		{
			if (!this.m_PassiveAi && this.CurrentTarget && (this.m_CurrentPath == null || this.m_CurrentPath.Count == 0))
			{
				if (!Physics.Linecast(this.m_EyeLocation.position, this.OffsetTargetPosition(), this.m_SightMask))
				{
					this.m_TrackObjectPosition = this.CurrentTarget.position;
					return false;
				}
				if (this.m_LastEndNode && !Physics.Linecast(this.m_LastEndNode.Position + Vector3.up * 5f, this.OffsetTargetPosition(), this.m_ObstructionLayers))
				{
					if (this.m_AvoidanceCooldownTime <= 0f)
					{
						this.m_TrackObjectPosition = this.m_LastEndNode.Position;
						this.m_LastEndNode = null;
						return false;
					}
				}
				else
				{
					if (!this.GetPath(this.OffsetTargetPosition(), true))
					{
						return this.TrackingLostEvents(AiThought.Retreat);
					}
					if (this.m_AvoidanceCooldownTime <= 0f)
					{
						this.m_TrackObjectPosition = this.CurrentTarget.position;
					}
					return false;
				}
			}
			return (GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding || !this.CurrentTarget || (this.CurrentTarget && Vector3.Distance(base.transform.position, this.CurrentTarget.position) > this.m_LoseTrackingVisibilityDistance)) && this.TrackingLostEvents(AiThought.Retreat);
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x0007CC66 File Offset: 0x0007AE66
		protected virtual bool TrackingLostEvents(AiThought _repalcementThought)
		{
			if (!this.m_PassiveAi)
			{
				this.m_CurrentPath = null;
				this.SetTarget(null);
			}
			base.SetThought(_repalcementThought);
			return true;
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x0007CC88 File Offset: 0x0007AE88
		protected virtual void CheckIfStuck(Vector3 inputPosition)
		{
			if (this.m_MyLastCheckedPosition == Vector3.zero)
			{
				this.m_MyLastCheckedPosition = base.transform.position;
				return;
			}
			if (this.m_StuckCheckTimer > 5f)
			{
				if (Vector3.Distance(this.m_MyLastCheckedPosition, base.transform.position) < 5f)
				{
					this.m_CurrentPath = null;
				}
				this.m_MyLastCheckedPosition = base.transform.position;
				this.m_StuckCheckTimer = 0f;
				return;
			}
			this.m_StuckCheckTimer += Time.deltaTime;
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x0007CD19 File Offset: 0x0007AF19
		protected void DoWait(float timer, AiThought nextThought = AiThought.Idle, Action callback = null)
		{
			this.m_WaitCallback = callback;
			base.SetThought(AiThought.Wait);
			this.m_WaitTimer = timer;
			this.m_NextThought = nextThought;
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x0007CD38 File Offset: 0x0007AF38
		public void SetUseRunForWaypoints(bool useRun)
		{
			this.m_UseRunForWaypoints = useRun;
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x0007CD41 File Offset: 0x0007AF41
		protected void CheckSpeed(bool shouldRun)
		{
			if (shouldRun)
			{
				this.SetRun();
				this.m_RunDistanceBuffer = this.m_RunDistance - 1.5f;
				return;
			}
			this.SetWalk();
			this.m_RunDistanceBuffer = this.m_RunDistance;
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x0007CD71 File Offset: 0x0007AF71
		protected void SetRun()
		{
			this.m_CurrentMoveSpeed = this.m_RunSpeed;
			this.m_CurrentTurnRate = this.m_RunTurnSpeed;
			this.SetAnimatiorMovement(this.m_RunMode);
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x0007CD97 File Offset: 0x0007AF97
		protected void SetWalk()
		{
			this.m_CurrentMoveSpeed = this.m_WalkSpeed;
			this.m_CurrentTurnRate = this.m_WalkTurnSpeed;
			this.SetAnimatiorMovement(this.m_WalkMode);
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x0007CDBD File Offset: 0x0007AFBD
		protected void SetAnimatiorMovement(int _movemetType)
		{
			this.m_AnimationController.SetInteger("MovementMode", _movemetType);
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x0007CDD0 File Offset: 0x0007AFD0
		protected void SetAnimatiorAttack(int _attackType)
		{
			if (_attackType <= 0)
			{
				return;
			}
			if (!this.m_PassiveAi)
			{
				this.m_AnimationController.SetTrigger("Attack_" + _attackType.ToString());
			}
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x0007CDFB File Offset: 0x0007AFFB
		protected void SetAnimationTrigger(string _Trigger)
		{
			this.m_AnimationController.SetTrigger(_Trigger);
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0007CE09 File Offset: 0x0007B009
		protected void SetMoveDirection(Vector3 moveDirection)
		{
			this.m_MoveDir.x = moveDirection.x * this.m_CurrentMoveSpeed;
			this.m_MoveDir.z = moveDirection.z * this.m_CurrentMoveSpeed;
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x0007CE3C File Offset: 0x0007B03C
		public void SetTarget(Transform newTarget)
		{
			if (this.CurrentTarget != newTarget)
			{
				this.PreviousTarget = this.CurrentTarget;
				this.CurrentTarget = newTarget;
				if (!this.m_PassiveAi)
				{
					GameManager.Instance.AiGlobalNetwork.CheckCombatStatus();
				}
				if (this is Ch4_SoundBasedAI)
				{
					for (int i = 0; i < GameManager.Instance.AiGlobalNetwork.ListeningAi.Count; i++)
					{
						if (this != GameManager.Instance.AiGlobalNetwork.ListeningAi[i])
						{
							GameManager.Instance.AiGlobalNetwork.ListeningAi[i].SetTarget(newTarget);
						}
					}
				}
			}
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x0007CEE3 File Offset: 0x0007B0E3
		public virtual void SetAiFollowTarget(BaseAiController aiToFollow)
		{
			this.m_CurrentAiToFollow = aiToFollow;
			this.m_WaypointMode = AiWaypointMode.Follow_Ai;
			base.SetThought(AiThought.UseWaypoints);
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x0007CEFA File Offset: 0x0007B0FA
		public void SetStartingThought(AiThought startingThought)
		{
			this.m_StartingThought = startingThought;
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0007CF04 File Offset: 0x0007B104
		private AudioObject PlayAudio(ref AudioClip[] audioClips, bool is2D = false)
		{
			if (audioClips == null || audioClips.Length == 0)
			{
				return null;
			}
			int num = Random.Range(0, audioClips.Length);
			AudioClip audioClip = audioClips[num];
			AudioObject audioObject;
			if (is2D)
			{
				audioObject = GameManager.Instance.AudioManager.Play(audioClip, AudioObjectType.SOUND_EFFECT, 0, false);
			}
			else
			{
				audioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioClip, this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			}
			audioClips[num] = audioClips[0];
			audioClips[0] = audioClip;
			return audioObject;
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x0007CF75 File Offset: 0x0007B175
		public void ForceDeath(Vector3 position)
		{
			this.m_HitPosition = position;
			this.CurrentTarget = null;
			this.m_CurrentHealth = 0;
			base.SetThought(AiThought.Die);
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x0007CF94 File Offset: 0x0007B194
		protected void SendOnWaypointComplete()
		{
			this.OnWaypointComplete.Send(this);
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x0007CFA2 File Offset: 0x0007B1A2
		protected void SendOnDeath()
		{
			this.OnDeath.Send(this);
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x0007CFB0 File Offset: 0x0007B1B0
		protected void SendOnHide()
		{
			this.OnHide.Send(this);
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x0007CFBE File Offset: 0x0007B1BE
		protected void SendOnRespawn()
		{
			this.OnRespawn.Send(this);
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x0007CFCC File Offset: 0x0007B1CC
		protected void SendOnDistanceActivate()
		{
			this.OnDistanceActivate.Send(this);
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x0007CFDA File Offset: 0x0007B1DA
		protected void SendOnActive()
		{
			this.OnActivate.Send(this);
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x0007CFE8 File Offset: 0x0007B1E8
		protected void SendOnSpotted()
		{
			this.OnSpotted.Send(this);
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x0007CFF6 File Offset: 0x0007B1F6
		protected void SendOnRetreat()
		{
			this.OnRetreat.Send(this);
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x0007D004 File Offset: 0x0007B204
		protected override void OnDisposed()
		{
			this.OnWaypointComplete = null;
			this.OnDeath = null;
			this.OnHide = null;
			this.OnRespawn = null;
			this.OnDistanceActivate = null;
			this.OnActivate = null;
			this.OnSpotted = null;
			this.OnRetreat = null;
			base.OnDisposed();
		}

		// Token: 0x04001524 RID: 5412
		[Header("Layer Options")]
		[SerializeField]
		protected LayerMask m_TargetableEntityLayers;

		// Token: 0x04001525 RID: 5413
		[SerializeField]
		protected LayerMask m_ObstructionLayers;

		// Token: 0x04001526 RID: 5414
		[Header("Animation Options")]
		[SerializeField]
		protected Animator m_AnimationController;

		// Token: 0x04001527 RID: 5415
		[SerializeField]
		protected float m_AwakeAnimationWaitTime;

		// Token: 0x04001528 RID: 5416
		[Header("Movement Options")]
		[SerializeField]
		protected bool m_PassiveAi;

		// Token: 0x04001529 RID: 5417
		[SerializeField]
		protected AiThought m_StartingThought;

		// Token: 0x0400152A RID: 5418
		[SerializeField]
		protected float m_WalkSpeed = 3f;

		// Token: 0x0400152B RID: 5419
		[SerializeField]
		protected float m_WalkTurnSpeed = 3f;

		// Token: 0x0400152C RID: 5420
		[SerializeField]
		protected float m_RunSpeed = 6f;

		// Token: 0x0400152D RID: 5421
		[SerializeField]
		protected float m_RunTurnSpeed = 3f;

		// Token: 0x0400152E RID: 5422
		[Header("Gravity Options")]
		[SerializeField]
		protected bool m_EnableGravity = true;

		// Token: 0x0400152F RID: 5423
		[SerializeField]
		protected float m_GravityMultiplier = 3f;

		// Token: 0x04001530 RID: 5424
		[Header("Avoidance Options")]
		[SerializeField]
		private bool m_EnableAvoidance = true;

		// Token: 0x04001531 RID: 5425
		[Header("Tracking Options")]
		[SerializeField]
		protected Transform m_EyeLocation;

		// Token: 0x04001532 RID: 5426
		[SerializeField]
		protected Transform m_KneeLocation;

		// Token: 0x04001533 RID: 5427
		[SerializeField]
		protected float m_ActivationDistance = 10f;

		// Token: 0x04001534 RID: 5428
		[SerializeField]
		protected float m_VisibilityDistance = 50f;

		// Token: 0x04001535 RID: 5429
		[SerializeField]
		[Range(0f, 180f)]
		protected float m_TargetVisibilityAngle = 80f;

		// Token: 0x04001536 RID: 5430
		[SerializeField]
		protected float m_LoseTrackingVisibilityDistance = 200f;

		// Token: 0x04001537 RID: 5431
		[SerializeField]
		protected float m_RunDistance = 15f;

		// Token: 0x04001538 RID: 5432
		[SerializeField]
		protected float m_UseNodePathDistance = 15f;

		// Token: 0x04001539 RID: 5433
		[SerializeField]
		protected bool m_EnableSpottedAnimation;

		// Token: 0x0400153A RID: 5434
		[SerializeField]
		protected float m_SpottedAnimationWaitTime;

		// Token: 0x0400153B RID: 5435
		[Header("Health Options")]
		[SerializeField]
		protected bool m_IsInvincible;

		// Token: 0x0400153C RID: 5436
		[SerializeField]
		protected int m_Health;

		// Token: 0x0400153D RID: 5437
		[Header("Attack Options")]
		[SerializeField]
		protected float m_AttackDistance = 5f;

		// Token: 0x0400153E RID: 5438
		[SerializeField]
		protected float m_AttackPower = 1f;

		// Token: 0x0400153F RID: 5439
		[SerializeField]
		protected List<BaseAiController.AnimationSettings> m_AnimationSettings;

		// Token: 0x04001540 RID: 5440
		[Header("Waypoint Options")]
		[SerializeField]
		protected AiWaypointMode m_WaypointMode;

		// Token: 0x04001541 RID: 5441
		[SerializeField]
		protected bool m_UseRunForWaypoints;

		// Token: 0x04001542 RID: 5442
		[SerializeField]
		protected bool m_UseRotateAtEndWaypoint;

		// Token: 0x04001543 RID: 5443
		[SerializeField]
		protected Vector3 m_MoveToVectorPoint;

		// Token: 0x04001544 RID: 5444
		[SerializeField]
		protected List<WaypointNode> m_CurrentWaypointList;

		// Token: 0x04001545 RID: 5445
		[SerializeField]
		protected BaseAiController m_CurrentAiToFollow;

		// Token: 0x04001546 RID: 5446
		[Header("Death Options")]
		[SerializeField]
		protected Transform m_RagdollParent;

		// Token: 0x04001547 RID: 5447
		[SerializeField]
		protected List<BaseAiController.InkDeathEffect> m_InkDeathEffect;

		// Token: 0x04001549 RID: 5449
		protected Collider m_CurrentTargetCollider;

		// Token: 0x0400154C RID: 5452
		protected CharacterController m_CharacterController;

		// Token: 0x0400154D RID: 5453
		protected CollisionFlags m_CollisionFlags;

		// Token: 0x0400154E RID: 5454
		protected int m_CurrentHealth;

		// Token: 0x0400154F RID: 5455
		protected Vector3 m_MoveDir = Vector3.zero;

		// Token: 0x04001550 RID: 5456
		protected bool m_PreviouslyGrounded;

		// Token: 0x04001551 RID: 5457
		protected float m_CurrentMoveSpeed;

		// Token: 0x04001552 RID: 5458
		protected float m_CurrentTurnRate = 3f;

		// Token: 0x04001553 RID: 5459
		protected float m_RunDistanceBuffer;

		// Token: 0x04001554 RID: 5460
		protected float m_AttackDistanceBuffer;

		// Token: 0x04001555 RID: 5461
		protected List<PathfinderNode> m_CurrentPath;

		// Token: 0x04001556 RID: 5462
		protected Vector3 m_TrackObjectPosition;

		// Token: 0x04001557 RID: 5463
		protected Vector3 m_PlayerLastCheckedPosition;

		// Token: 0x04001558 RID: 5464
		protected Vector3 m_MyLastCheckedPosition;

		// Token: 0x04001559 RID: 5465
		protected float m_StuckCheckTimer;

		// Token: 0x0400155A RID: 5466
		protected int m_WaypointIndex;

		// Token: 0x0400155B RID: 5467
		protected float m_TimescaleDistanceIncrease;

		// Token: 0x0400155C RID: 5468
		protected Vector3 AiToFollow_Offset;

		// Token: 0x0400155D RID: 5469
		protected PathfinderNode m_LastEndNode;

		// Token: 0x0400155E RID: 5470
		protected float m_PlayerMoveDistanceBeforeRepathing = 5f;

		// Token: 0x0400155F RID: 5471
		protected float m_DistanceToAcceptNodeReached = 3f;

		// Token: 0x04001560 RID: 5472
		protected float m_WaitTimer;

		// Token: 0x04001561 RID: 5473
		protected AiThought m_NextThought;

		// Token: 0x04001562 RID: 5474
		protected Vector3 m_AvoidanceLastPosition;

		// Token: 0x04001563 RID: 5475
		protected float m_AvoidanceCooldownTime;

		// Token: 0x04001564 RID: 5476
		protected List<Ragdoll> m_Ragdolls;

		// Token: 0x04001565 RID: 5477
		protected Vector3 m_HitPosition;

		// Token: 0x04001566 RID: 5478
		protected Action m_WaitCallback;

		// Token: 0x04001567 RID: 5479
		private AudioClip[] m_HitAudio;

		// Token: 0x04001568 RID: 5480
		protected int m_WalkMode = 1;

		// Token: 0x04001569 RID: 5481
		protected int m_RunMode = 2;

		// Token: 0x0400156A RID: 5482
		protected LayerMask m_SightMask;

		// Token: 0x0400156B RID: 5483
		protected WeaponInfo m_WeaponInfo;

		// Token: 0x0400156C RID: 5484
		protected RaycastHit m_RaycastHit;

		// Token: 0x0400156D RID: 5485
		private Vector3 m_RaiseFromGroundOffset = new Vector3(0f, 0.5f, 0f);

		// Token: 0x0400156F RID: 5487
		private Collider[] fnt_NearbyEntities = new Collider[10];

		// Token: 0x020005B7 RID: 1463
		[Serializable]
		public class InkDeathEffect
		{
			// Token: 0x040022C4 RID: 8900
			public InkExplosionEffect InkExplosion;

			// Token: 0x040022C5 RID: 8901
			public Renderer Renderer;
		}

		// Token: 0x020005B8 RID: 1464
		[Serializable]
		public class AnimationSettings
		{
			// Token: 0x040022C6 RID: 8902
			public AnimationClip Clip;

			// Token: 0x040022C7 RID: 8903
			public int Frame;
		}
	}
}
