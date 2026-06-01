using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000130 RID: 304
public class BruteBorisAi : TMGMonoBehaviour
{
	// Token: 0x14000065 RID: 101
	// (add) Token: 0x06000EBA RID: 3770 RVA: 0x00056C00 File Offset: 0x00054E00
	// (remove) Token: 0x06000EBB RID: 3771 RVA: 0x00056C38 File Offset: 0x00054E38
	public event EventHandler OnBegin;

	// Token: 0x14000066 RID: 102
	// (add) Token: 0x06000EBC RID: 3772 RVA: 0x00056C70 File Offset: 0x00054E70
	// (remove) Token: 0x06000EBD RID: 3773 RVA: 0x00056CA8 File Offset: 0x00054EA8
	public event EventHandler OnCartSmashed;

	// Token: 0x14000067 RID: 103
	// (add) Token: 0x06000EBE RID: 3774 RVA: 0x00056CE0 File Offset: 0x00054EE0
	// (remove) Token: 0x06000EBF RID: 3775 RVA: 0x00056D18 File Offset: 0x00054F18
	public event EventHandler OnDoorSmashed;

	// Token: 0x14000068 RID: 104
	// (add) Token: 0x06000EC0 RID: 3776 RVA: 0x00056D50 File Offset: 0x00054F50
	// (remove) Token: 0x06000EC1 RID: 3777 RVA: 0x00056D88 File Offset: 0x00054F88
	public event EventHandler OnTired;

	// Token: 0x14000069 RID: 105
	// (add) Token: 0x06000EC2 RID: 3778 RVA: 0x00056DC0 File Offset: 0x00054FC0
	// (remove) Token: 0x06000EC3 RID: 3779 RVA: 0x00056DF8 File Offset: 0x00054FF8
	public event EventHandler OnHit;

	// Token: 0x1400006A RID: 106
	// (add) Token: 0x06000EC4 RID: 3780 RVA: 0x00056E30 File Offset: 0x00055030
	// (remove) Token: 0x06000EC5 RID: 3781 RVA: 0x00056E68 File Offset: 0x00055068
	public event EventHandler OnDeath;

	// Token: 0x1400006B RID: 107
	// (add) Token: 0x06000EC6 RID: 3782 RVA: 0x00056EA0 File Offset: 0x000550A0
	// (remove) Token: 0x06000EC7 RID: 3783 RVA: 0x00056ED8 File Offset: 0x000550D8
	public event EventHandler OnComplete;

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x00056F0D File Offset: 0x0005510D
	public Transform CartParent
	{
		get
		{
			return this.m_CartParentTransform;
		}
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x00056F15 File Offset: 0x00055115
	public override void Init()
	{
		base.Init();
		this.m_CharacterController = base.GetComponent<CharacterController>();
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x00056F2C File Offset: 0x0005512C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		GameManager.Instance.CharacterManager.BruteBoris = this;
		this.m_Bone.SetActive(false);
		this.m_ThrowableCartObject.SetActive(false);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Walk.name, "Stomp", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Walk.name, "Stomp", 20);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_BattleDeath.name, "ShakeCamera", 117);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Charge.name, "Stomp", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Charge.name, "Stomp", 19);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_ThrowWalk.name, "Stomp", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_ThrowWalk.name, "Stomp", 20);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Attack1.name, "Attack1", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Attack2.name, "Attack2", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Attack1.name, "DoAttack", 15);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Attack2.name, "DoAttack", 15);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_JumpStart.name, "DoJump", 22);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_GroundPound.name, "DoSmash", 30);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_GroundPound.name, "PlaySmashAudio", 0);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_PickupCart.name, "PickupCart", 30);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_ThrowCart.name, "ThrowCart", 26);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Reveal.name, "RevealGrabCart", 15);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Reveal.name, "HenryDialogue", 80);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Reveal.name, "UnlockPlayer", 430);
		this.m_LockPhysics = true;
		base.transform.position = this.m_RevealPosition.position + this.m_RevealPosition.forward * -5f;
		base.transform.rotation = this.m_RevealPosition.rotation;
		this.m_GutsCollider.enabled = false;
		this.m_RumbleClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Rumble_Loop_01");
		this.m_AudioSwitch = base.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x06000ECB RID: 3787 RVA: 0x00057208 File Offset: 0x00055408
	public void DoRevealSequence()
	{
		bool flag = false;
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data != null)
		{
			flag = GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HasBorisBone;
		}
		this.m_Bone.SetActive(flag);
		this.m_ThrowableCartObject.SetActive(true);
		GameManager.Instance.Player.transform.SetParent(null);
		GameManager.Instance.Player.GoToAndLookAt(this.m_PlayerLandPoint);
		base.transform.position = this.m_RevealPosition.position;
		this.m_AnimationController.speed = 1f;
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_Anim_Reveal.name, "Reveal", 0);
		this.m_AnimationController.SetTrigger("Reveal");
		this.m_CartRevealAnimator.SetTrigger("Reveal");
		this.m_LockPhysics = true;
		this.DoWait(15f, delegate
		{
			this.SetThought(BruteBorisAi.BorisThought.PHASE1);
		});
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x0005730C File Offset: 0x0005550C
	public void Reset()
	{
		this.m_AnimationController.SetTrigger("Reset");
		this.m_DoingSpecialAttack = false;
		this.m_SpecialAttackCooldown = 5f;
		this.m_SpecialAttackCount = 0;
		this.m_DidJump = false;
		this.m_IsTired = false;
		this.CanSpawnInk = true;
		this.m_AvoidanceCooldownTime = 0.5f;
		this.m_TrackObjectPosition = Vector3.zero;
		this.m_WaitCallback = null;
		this.m_WaitTimer = 0f;
		this.m_IsCartPickedUp = false;
		this.m_MoveDir = Vector3.zero;
		this.m_GravityPower = Vector3.zero;
		this.CurrentPhase = BruteBorisAi.BorisThought.PHASE1;
		this.CurrentThought = BruteBorisAi.BorisThought.NONE;
		this.m_IsDoingPickupAnimation = false;
		this.m_CartRestocked = true;
		this.m_HasSmashedDoor = false;
		this.m_ThrowableCartObject.transform.localPosition = this.m_CartPath[0].localPosition;
		if (this.m_GrabbedObject)
		{
			Object.Destroy(this.m_GrabbedObject);
		}
		if (this.m_ActiveCart)
		{
			this.m_ActiveCart.transform.DOKill(false);
			Object.Destroy(this.m_ActiveCart);
			this.m_ActiveCart = null;
		}
	}

	// Token: 0x06000ECD RID: 3789 RVA: 0x00057425 File Offset: 0x00055625
	public void WarpToStartLocation()
	{
		base.transform.position = this.m_BorisWarpPoint.position;
		base.transform.eulerAngles = this.m_BorisWarpPoint.eulerAngles;
	}

	// Token: 0x06000ECE RID: 3790 RVA: 0x00057453 File Offset: 0x00055653
	public void SetCartActive(bool active)
	{
		this.m_CartParentTransform.gameObject.SetActive(active);
	}

	// Token: 0x06000ECF RID: 3791 RVA: 0x00057466 File Offset: 0x00055666
	public void SetCartParent(bool Unparent = false)
	{
		if (Unparent)
		{
			this.m_CartObjectToParent.SetParent(null);
			return;
		}
		if (this.m_CartObjectToParent)
		{
			this.m_CartObjectToParent.SetParent(this.m_CartParentTransform);
		}
	}

	// Token: 0x06000ED0 RID: 3792 RVA: 0x00057496 File Offset: 0x00055696
	public void Reveal()
	{
		this.m_AudioSwitch.Play("reveal");
	}

	// Token: 0x06000ED1 RID: 3793 RVA: 0x000574A8 File Offset: 0x000556A8
	public void UnlockPlayer()
	{
		this.OnBegin.Send(this);
		Transform freeRoamCam = GameManager.Instance.GameCamera.FreeRoamCam;
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.InsertCallback(num, delegate
		{
			freeRoamCam.SetParent(null);
			this.m_CartDestroy.transform.position = this.m_CartParentTransform.position;
			this.m_CartDestroy.Destroy(this.m_CartDestroy.transform.position, 30f, 15f, 2f);
			S13AudioManager.Instance.InvokeEvent("evt_haunted_house_cart_smashed", 0f);
		});
		sequence.Insert(num, freeRoamCam.DOMoveX(this.m_PlayerLandPoint.position.x, 1f, false));
		sequence.Insert(num, freeRoamCam.DOMoveZ(this.m_PlayerLandPoint.position.z, 1f, false));
		sequence.Insert(num, freeRoamCam.DOMoveY(this.m_PlayerLandPoint.position.y - 2f, 1f, false));
		sequence.Insert(num, freeRoamCam.DORotate(new Vector3(-90f, 0f, -90f), 1f, RotateMode.Fast));
		sequence.InsertCallback(1f, delegate
		{
			this.transform.position = this.m_BorisWarpPoint.position;
		});
		num += 1.5f;
		sequence.Insert(num, freeRoamCam.DORotate(this.m_PlayerLandPoint.eulerAngles, 1f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		sequence.Insert(num, freeRoamCam.DOMove(GameManager.Instance.Player.HeadContainer.position, 1f, false).SetEase(Ease.InOutQuad));
		sequence.OnComplete(delegate
		{
			this.OnCartSmashed.Send(this);
			GameManager.Instance.GameCamera.ExitFreeRoamCam();
			GameManager.Instance.Player.SetLock(false, false);
			if (GameManager.Instance.Player.WeaponGameObject)
			{
				GameManager.Instance.Player.WeaponGameObject.SetActive(true);
			}
		});
	}

	// Token: 0x06000ED2 RID: 3794 RVA: 0x0005763F File Offset: 0x0005583F
	public void SetTarget(Transform NewTarget)
	{
		this.m_MoveToTargetTransform = NewTarget;
	}

	// Token: 0x06000ED3 RID: 3795 RVA: 0x00057648 File Offset: 0x00055848
	public void SetThought(BruteBorisAi.BorisThought Thought)
	{
		this.PreviousThought = this.CurrentThought;
		this.CurrentThought = Thought;
	}

	// Token: 0x06000ED4 RID: 3796 RVA: 0x00057660 File Offset: 0x00055860
	private void SetTired()
	{
		if (!this.m_IsTired)
		{
			this.OnTired.Send(this);
			this.m_TurnSpeed = 8f;
			this.m_IsTired = true;
			this.m_AnimationController.SetInteger("MovementMode", 0);
			this.m_AnimationController.SetBool("Tired", true);
			this.m_GutsCollider.enabled = true;
			this.SetTarget(null);
			if (this.CurrentThought != BruteBorisAi.BorisThought.PHASE3)
			{
				this.m_TrackObjectPosition = GameManager.Instance.Player.transform.position;
			}
			else
			{
				this.m_TrackObjectPosition = this.m_ThrowLocation.position + this.m_ThrowLocation.forward * 10f;
			}
			this.PreviousThought = this.CurrentThought;
			this.SetThought(BruteBorisAi.BorisThought.NONE);
			this.SpawnInkSequence();
		}
	}

	// Token: 0x06000ED5 RID: 3797 RVA: 0x00057734 File Offset: 0x00055934
	private void Phase1()
	{
		this.m_LockPhysics = false;
		this.m_TurnSpeed = 5f;
		if (this.m_DoingSpecialAttack)
		{
			this.SetTarget(null);
			this.m_TrackObjectPosition = base.transform.position + base.transform.forward * 5f;
			this.m_MoveDir = base.transform.forward * this.m_ChargeSpeed * Time.deltaTime;
			this.m_SpecialAttackCooldown = this.m_ChargeCooldown;
			this.m_ChargeSafetyTimer += Time.deltaTime;
			if (Physics.CheckSphere(this.m_KneeTransform.position + base.transform.forward, 1.4f, this.m_AttackableLayers))
			{
				this.m_AnimationController.SetTrigger("ChargeThrough");
				this.AttackTarget(base.transform.forward * 4f, 2f, false);
				this.m_AnimationController.SetInteger("ChargeAnim", Random.Range(0, 3));
				return;
			}
			if (Physics.CheckSphere(this.m_KneeTransform.position + Vector3.up + base.transform.forward * 3f, 2f, this.m_ObstructionLayers + LayerMask.GetMask(new string[] { "Player" })) || this.m_ChargeSafetyTimer > 6f)
			{
				this.m_AnimationController.SetTrigger("ChargeEnd");
				this.m_DoingSpecialAttack = false;
				this.m_ChargeSafetyTimer = 0f;
				this.AttackTarget(base.transform.forward * 4f, 4f, false);
				this.DoWait(1.6f, delegate
				{
					this.m_SpecialAttackCount++;
					if (this.m_SpecialAttackCount >= 3)
					{
						this.SetTired();
					}
				});
				return;
			}
		}
		else
		{
			this.m_AnimationController.ResetTrigger("ChargeEnd");
			this.SetTarget(GameManager.Instance.Player.transform);
			if (Vector3.Distance(base.transform.position, this.m_MoveToTargetTransform.position) > 12f && this.m_SpecialAttackCooldown <= 0f)
			{
				if (Vector3.Angle(base.transform.forward, this.m_MoveToTargetTransform.position - base.transform.position) < 15f)
				{
					this.m_AnimationController.SetInteger("MovementMode", 0);
					this.m_AnimationController.SetTrigger("ChargeStart");
					this.m_AudioSwitch.Play("charge");
					this.m_DoingSpecialAttack = true;
					this.DoWait(2f, delegate
					{
						this.m_TrackObjectPosition = GameManager.Instance.Player.transform.position;
						base.transform.rotation = this.FaceDirection(false);
					});
					return;
				}
				this.WalkAndPunch(true);
				return;
			}
			else
			{
				this.WalkAndPunch(true);
			}
		}
	}

	// Token: 0x06000ED6 RID: 3798 RVA: 0x00057A00 File Offset: 0x00055C00
	private void Phase2()
	{
		this.m_LockPhysics = false;
		this.m_TurnSpeed = 5f;
		float num = this.m_JumpForwardForce;
		if (this.m_DoingSpecialAttack)
		{
			if (this.m_DidJump)
			{
				this.SetTarget(null);
				if (!this.m_HasSmashedDoor)
				{
					this.m_TrackObjectPosition = this.m_SmashDoorPosition.position;
					num = this.m_JumpForwardForce * 1.3f;
				}
				else
				{
					this.m_TrackObjectPosition = GameManager.Instance.Player.transform.position;
				}
				if (!this.m_CharacterController.isGrounded)
				{
					this.m_MoveDir = base.transform.forward * num * Vector3.Distance(base.transform.position, this.m_TrackObjectPosition) * Time.deltaTime;
				}
				else if (this.m_GravityPower.y < 0f)
				{
					this.m_dustCloud.Emit(30);
					this.AttackTarget(Vector3.zero, 10f, false);
					this.m_DoingSpecialAttack = false;
					this.m_AnimationController.SetTrigger("JumpEnd");
					this.m_DidJump = false;
					this.m_AudioSwitch.Play("land");
					if (!this.m_HasSmashedDoor)
					{
						this.OnDoorSmashed.Send(this);
						this.m_HasSmashedDoor = true;
					}
					this.ApplyShake(2f);
					this.DoWait(1f, delegate
					{
						this.m_SpecialAttackCount++;
						if (this.m_SpecialAttackCount >= 3)
						{
							this.SetTired();
						}
					});
				}
			}
			this.m_AnimationController.SetInteger("MovementMode", 0);
			this.m_SpecialAttackCooldown = this.m_JumpCooldown;
			return;
		}
		this.m_AnimationController.ResetTrigger("JumpEnd");
		this.SetTarget(GameManager.Instance.Player.transform);
		if (Vector3.Distance(base.transform.position, this.m_MoveToTargetTransform.position) > 12f && this.m_SpecialAttackCooldown <= 0f)
		{
			this.m_AnimationController.SetInteger("MovementMode", 0);
			this.m_AnimationController.SetTrigger("JumpStart");
			this.m_DoingSpecialAttack = true;
			return;
		}
		this.WalkAndPunch(true);
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x00057C13 File Offset: 0x00055E13
	public void DoJump()
	{
		this.m_DidJump = true;
		this.Jump(this.m_JumpPower);
		this.m_AudioSwitch.Play("jump");
	}

	// Token: 0x06000ED8 RID: 3800 RVA: 0x00057C38 File Offset: 0x00055E38
	private void Phase3()
	{
		this.m_LockPhysics = false;
		this.m_TurnSpeed = 5f;
		this.SetTarget(null);
		if (this.m_IsCartPickedUp)
		{
			if (Vector3.Distance(base.transform.position, this.m_ThrowLocation.position) > 2f)
			{
				this.WalkAndPunch(false);
				return;
			}
			this.m_TrackObjectPosition = GameManager.Instance.Player.transform.position;
			this.FaceDirection(true);
			if (!this.m_IsDoingPickupAnimation)
			{
				this.m_IsDoingPickupAnimation = true;
				base.transform.position = this.m_ThrowLocation.position;
				this.m_AnimationController.ResetTrigger("PickupCart");
				this.m_AnimationController.SetInteger("MovementMode", 0);
				this.m_AnimationController.SetTrigger("ThrowCart");
				this.m_GrabbedObject.GetComponentInChildren<S13Switch>().Play("toss");
				this.DoCartRestockSequence();
				this.DoWait(2f, null);
				return;
			}
		}
		else if (Vector3.Distance(base.transform.position, GameManager.Instance.Player.transform.position) < 5f)
		{
			if (!this.m_IsDoingPickupAnimation)
			{
				this.m_TrackObjectPosition = GameManager.Instance.Player.transform.position;
				this.WalkAndPunch(true);
				return;
			}
		}
		else
		{
			if (Vector3.Distance(base.transform.position, this.m_GrabLocation.position) > 2f || !this.m_CartRestocked)
			{
				this.m_TrackObjectPosition = this.m_GrabLocation.position;
				this.WalkAndPunch(true);
				return;
			}
			base.transform.position = this.m_GrabLocation.position;
			this.m_TrackObjectPosition = this.m_GrabLocation.position + this.m_GrabLocation.forward * 5f;
			if (!this.m_IsDoingPickupAnimation)
			{
				this.m_IsDoingPickupAnimation = true;
				this.m_AnimationController.ResetTrigger("ThrowCart");
				this.m_AnimationController.SetInteger("MovementMode", 0);
				this.m_AnimationController.SetTrigger("PickupCart");
				return;
			}
			if (this.m_GrabbedObject && this.m_CartRestocked)
			{
				this.m_GrabbedObject.transform.SetParent(this.m_GrabHand);
				this.m_GrabbedObject.transform.localPosition = new Vector3(0f, 2.7f, 4f);
				this.m_GrabbedObject.transform.localEulerAngles = new Vector3(178f, 124f, -5.2f);
				this.m_GrabbedObject.GetComponentInChildren<S13Switch>().Play("pickup");
				if (!this.m_IsCartPickedUp)
				{
					this.DoCartRestockSequence();
					this.m_TrackObjectPosition = this.m_ThrowLocation.position;
					this.m_IsCartPickedUp = true;
					this.m_IsDoingPickupAnimation = false;
				}
			}
		}
	}

	// Token: 0x06000ED9 RID: 3801 RVA: 0x00057F10 File Offset: 0x00056110
	public void PickupCart()
	{
		this.m_GrabbedObject = Object.Instantiate<GameObject>(this.m_ActiveCart);
		this.m_GrabbedObject.transform.position = this.m_ActiveCart.transform.position;
		this.m_GrabbedObject.transform.eulerAngles = this.m_ActiveCart.transform.eulerAngles;
		Object.Destroy(this.m_ActiveCart);
		this.m_ActiveCart = null;
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x00057F80 File Offset: 0x00056180
	public void ThrowCart()
	{
		this.m_IsCartPickedUp = false;
		this.m_GrabbedObject.transform.SetParent(null);
		Rigidbody component = this.m_GrabbedObject.GetComponent<Rigidbody>();
		ThrowableObject component2 = this.m_GrabbedObject.GetComponent<ThrowableObject>();
		component.isKinematic = false;
		component2.Initialize(component2.WeaponInfo, base.transform.forward * 50f + Vector3.up * 10f, false);
		component2.Throw();
		this.m_GrabbedObject = null;
		this.DoWait(1f, delegate
		{
			this.m_SpecialAttackCount++;
			this.m_IsDoingPickupAnimation = false;
			if (this.m_SpecialAttackCount >= 3)
			{
				this.SetTired();
			}
		});
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x0005801C File Offset: 0x0005621C
	public void HandleOnCartDestroyed(object sender, EventArgs e)
	{
		this.m_ActiveCart = null;
		this.DoCartRestockSequence();
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x0005802C File Offset: 0x0005622C
	private void DoCartRestockSequence()
	{
		if (this.m_ActiveCart)
		{
			return;
		}
		this.m_ActiveCart = Object.Instantiate<GameObject>(this.m_ThrowableCartObject);
		this.m_ActiveCart.GetComponent<EnemyHittableObject>().OnDestroyEvent += this.HandleOnCartDestroyed;
		this.m_ActiveCart.transform.SetParent(this.m_ThrowableCartObject.transform.parent);
		this.m_ActiveCart.transform.localPosition = this.m_CartPath[0].localPosition;
		this.m_CartRestocked = false;
		if (this.m_CartRestockSequence != null)
		{
			this.m_CartRestockSequence.Kill(false);
			this.m_CartRestockSequence = null;
		}
		this.m_CartRestockSequence = DOTween.Sequence();
		float num = 1f;
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < this.m_CartPath.Length; i++)
		{
			list.Add(this.m_CartPath[i].localPosition);
		}
		this.m_CartRestockSequence.Insert(num, this.m_ActiveCart.transform.DOLocalPath(list.ToArray(), 10f, PathType.CatmullRom, PathMode.Full3D, 10, null).SetLookAt(0.01f, new Vector3?(-this.m_ActiveCart.transform.right), null).SetEase(Ease.Linear));
		this.m_CartRestockSequence.OnComplete(delegate
		{
			this.m_CartRestocked = true;
		});
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x00058194 File Offset: 0x00056394
	private void WalkAndPunch(bool canPunch = true)
	{
		if (Physics.CheckSphere(this.m_AnimationController.transform.position, 3f, this.m_AttackableLayers) && canPunch)
		{
			this.m_AnimationController.SetInteger("MovementMode", 0);
			int num = Random.Range(1, 3);
			this.m_AnimationController.SetTrigger("Attack_" + num.ToString());
			this.DoWait(1f, null);
			return;
		}
		if (Vector3.Distance(this.m_TrackObjectPosition, base.transform.position) > 2f)
		{
			this.m_MoveDir = base.transform.forward * 5f * Time.deltaTime;
			this.m_AnimationController.SetInteger("MovementMode", 1);
			return;
		}
		this.m_AnimationController.SetInteger("MovementMode", 0);
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x00058274 File Offset: 0x00056474
	private void Update()
	{
		if (GameManager.Instance.isPaused)
		{
			return;
		}
		if (this.m_WaitTimer <= 0f && !this.m_IsTired)
		{
			if (this.CurrentThought == BruteBorisAi.BorisThought.PHASE1)
			{
				this.Phase1();
			}
			else if (this.CurrentThought == BruteBorisAi.BorisThought.PHASE2)
			{
				this.Phase2();
			}
			else if (this.CurrentThought == BruteBorisAi.BorisThought.PHASE3)
			{
				this.Phase3();
			}
		}
		if (this.m_SpecialAttackCooldown > 0f && this.CurrentThought != BruteBorisAi.BorisThought.NONE && !this.m_IsTired && this.m_WaitTimer <= 0f)
		{
			this.m_SpecialAttackCooldown -= Time.deltaTime;
		}
		if (this.m_WaitTimer <= 0f)
		{
			if (this.m_WaitCallback != null)
			{
				Action waitCallback = this.m_WaitCallback;
				this.m_WaitTimer = 0f;
				this.m_WaitCallback = null;
				waitCallback();
				return;
			}
		}
		else
		{
			this.m_WaitTimer -= Time.deltaTime;
		}
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x00058358 File Offset: 0x00056558
	private void FixedUpdate()
	{
		if (this.m_LockPhysics)
		{
			return;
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
		base.transform.rotation = this.FaceDirection(true);
		this.m_CharacterController.Move(this.m_MoveDir + this.m_GravityPower);
		this.m_MoveDir = Vector3.zero;
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x00058458 File Offset: 0x00056658
	private void Jump(float JumpPower)
	{
		this.m_GravityPower.y = JumpPower;
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x00058468 File Offset: 0x00056668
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

	// Token: 0x06000EE2 RID: 3810 RVA: 0x00058504 File Offset: 0x00056704
	public void AttackTarget(Vector3 _AttackPosition, float _AttackRadious = 4f, bool NoDamage = false)
	{
		Collider[] array = Physics.OverlapSphere(this.m_KneeTransform.position + _AttackPosition, _AttackRadious, this.m_AttackableLayers);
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
					for (int j = 0; j < this.m_FistWeaponInfo.Damage; j++)
					{
						GameManager.Instance.ShowHurtBorder(true);
					}
				}
				S13AudioManager.Instance.InvokeEvent("evt_player_hit_by_boris", 0f);
			}
		}
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x000586A8 File Offset: 0x000568A8
	private void AvoidObstacle(Vector3 targetPosition)
	{
		if (this.m_AvoidanceCooldownTime <= 0f)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(this.m_KneeTransform.position, (this.m_TrackObjectPosition + Vector3.up - base.transform.position).normalized, out raycastHit, this.m_AvoidanceDistance * 2f, this.m_ObstructionLayers))
			{
				List<Vector3> list = new List<Vector3>();
				Debug.DrawLine(this.m_KneeTransform.position, this.m_TrackObjectPosition + Vector3.up, Color.yellow, 2f);
				for (int i = -1; i <= 1; i++)
				{
					for (int j = -1; j <= 1; j++)
					{
						if ((i != 0 || j != 0) && Mathf.Abs(i) != Mathf.Abs(j))
						{
							Vector3 vector = this.m_KneeTransform.position + new Vector3((float)i, 0f, (float)j).normalized * this.m_AvoidanceDistance;
							if (!Physics.Linecast(this.m_KneeTransform.position, vector, this.m_ObstructionLayers))
							{
								list.Add(vector);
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
				this.m_TrackObjectPosition = vector2;
				this.m_AvoidanceCooldownTime = 1f;
				return;
			}
		}
		else
		{
			this.m_AvoidanceCooldownTime -= Time.deltaTime;
		}
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x00058878 File Offset: 0x00056A78
	public void Hit(bool isBaconSoup)
	{
		this.OnHit.Send(this);
		if (this.CurrentPhase != BruteBorisAi.BorisThought.PHASE3)
		{
			this.Hurt();
			return;
		}
		this.Death(isBaconSoup);
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x000588A0 File Offset: 0x00056AA0
	private void Hurt()
	{
		this.ResetTiredBoris();
		this.m_AnimationController.SetTrigger("Hit");
		this.m_AudioSwitch.Play("hit");
		this.ActivateParticles(1f);
		this.SpawnInkSequence();
		this.m_SpecialAttackCooldown = 5f;
		this.m_SpecialAttackCount = 0;
		this.m_GutsCollider.enabled = false;
		this.DoWait(2f, delegate
		{
			this.SetThought(this.CurrentPhase);
			this.PreviousThought = this.CurrentPhase;
		});
		this.m_AnimationController.SetTrigger("GroundPound");
		if (this.CurrentPhase == BruteBorisAi.BorisThought.PHASE1)
		{
			this.CurrentPhase = BruteBorisAi.BorisThought.PHASE2;
			this.m_SpecialAttackCooldown = 2f;
			return;
		}
		if (this.CurrentPhase == BruteBorisAi.BorisThought.PHASE2)
		{
			this.CurrentPhase = BruteBorisAi.BorisThought.PHASE3;
			this.DoCartRestockSequence();
		}
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x0005895C File Offset: 0x00056B5C
	private void Death(bool isBaconSoup)
	{
		if (this.m_CharacterController)
		{
			this.m_CharacterController.enabled = false;
		}
		this.SetThought(BruteBorisAi.BorisThought.NONE);
		base.transform.rotation = this.m_ThrowLocation.rotation;
		base.transform.position = this.m_ThrowLocation.position;
		if (isBaconSoup && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[5] != -1)
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[5] = GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[5] * 414;
			bool flag = false;
			if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[0] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[0] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[1] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[1] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[2] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[2] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[3] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[3] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[4] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[4] * 414 && GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionBools[5] == GameManager.Instance.GameData.CurrentSaveFile.CH4Data.InternecionValues[5] * 414)
			{
				GameManager.Instance.GameData.CurrentSaveFile.Internecions[3] = 4;
				flag = true;
			}
			GameManager.Instance.GameDataManager.Save(true, false);
			if (flag)
			{
				GameManager.Instance.GameCamera.VisionEffect.BeginEffect(false);
				DOTween.Sequence().InsertCallback(1f, delegate
				{
					GameManager.Instance.GameCamera.VisionEffect.EndEffect(false);
				});
				this.m_RumbleAudio = GameManager.Instance.AudioManager.Play(this.m_RumbleClip, AudioObjectType.SOUND_EFFECT, -1, false);
				GameManager.Instance.GameCamera.transform.DOShakePosition(5f, 0.1f, 15, 90f, false, false).OnComplete(new TweenCallback(this.ScreenRumbleOnComplete));
			}
		}
		this.OnDeath.Send(this);
		this.m_Bone.SetActive(false);
		this.m_LockPhysics = true;
		this.m_GutsCollider.enabled = false;
		this.ActivateParticles(6f);
		this.m_AnimationController.SetBool("Tired", false);
		this.m_AnimationController.SetTrigger("Dead");
		this.m_AudioSwitch.Play("battle_fall");
		DOTween.Sequence().InsertCallback(3.8f, new TweenCallback(this.ActualDeath));
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x00058CE8 File Offset: 0x00056EE8
	private void ScreenRumbleOnComplete()
	{
		GameManager.Instance.GameCamera.transform.DOKill(false);
		GameManager.Instance.GameCamera.transform.DOLocalMove(Vector3.zero, 0.5f, false);
		this.m_RumbleAudio.AudioSource.DOFade(0f, 1f).OnComplete(delegate
		{
			if (this.m_RumbleAudio != null)
			{
				this.m_RumbleAudio.Clear();
				this.m_RumbleAudio = null;
			}
		});
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x00058D58 File Offset: 0x00056F58
	private void ActualDeath()
	{
		base.transform.rotation = this.m_ThrowLocation.rotation;
		base.transform.position = this.m_ThrowLocation.position;
		this.DisableParticles();
		this.m_dustCloud.Emit(30);
		this.AttackTarget(-base.transform.forward * 4f, 10f, true);
		GameManager.Instance.GameCamera.transform.DOKill(false);
		GameManager.Instance.GameCamera.transform.DOShakePosition(0.4f, 1.2f, 18, 90f, false, true).SetEase(Ease.Linear).OnComplete(delegate
		{
			GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		});
		this.OnComplete.Send(this);
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x00058E3E File Offset: 0x0005703E
	private void ResetTiredBoris()
	{
		this.m_AnimationController.SetBool("Tired", false);
		this.m_IsTired = false;
		this.m_GutsCollider.enabled = false;
		this.SetThought(this.PreviousThought);
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x00058E70 File Offset: 0x00057070
	public void DoSmash()
	{
		this.m_dustCloud.Emit(30);
		if (Vector3.Distance(base.transform.position, GameManager.Instance.Player.transform.position) < 10f)
		{
			GameManager.Instance.Player.AddForce((-base.transform.right + base.transform.forward + Vector3.up * 0.5f) * 25f);
			this.ApplyShake(2f);
		}
		this.DoWait(1f, delegate
		{
			this.CurrentThought = this.CurrentPhase;
		});
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x00058F24 File Offset: 0x00057124
	private void SpawnInkSequence()
	{
		this.ActivateParticles(3f);
		this.m_AudioSwitch.Play("gush");
		this.m_InkSequence.Kill(false);
		this.m_InkSequence = DOTween.Sequence();
		float num = 5f;
		this.m_InkSequence.InsertCallback(num, new TweenCallback(this.ResetTiredBoris));
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x00058F84 File Offset: 0x00057184
	private void ActivateParticles(float duration)
	{
		for (int i = 0; i < this.m_HitInk.Length; i++)
		{
			ParticleSystem particleSystem = this.m_HitInk[i];
			ParticleSystem.MainModule main = particleSystem.main;
			particleSystem.Stop();
			main.duration = duration;
			particleSystem.Play();
		}
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x00058FC8 File Offset: 0x000571C8
	private void DisableParticles()
	{
		for (int i = 0; i < this.m_HitInk.Length; i++)
		{
			this.m_HitInk[i].Stop();
		}
	}

	// Token: 0x06000EEE RID: 3822 RVA: 0x00058FF5 File Offset: 0x000571F5
	private void DoWait(float waitTime, Action callback = null)
	{
		if (this.m_WaitCallback == null)
		{
			this.m_WaitTimer = waitTime;
			this.m_WaitCallback = callback;
			this.PreviousThought = this.CurrentThought;
		}
	}

	// Token: 0x06000EEF RID: 3823 RVA: 0x00059019 File Offset: 0x00057219
	public void ApplyAttack(int attackIndex)
	{
		this.m_AudioSwitch.Play((attackIndex == 0) ? "attack1" : "attack2");
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x00059035 File Offset: 0x00057235
	public void ApplyStomp()
	{
		this.m_AudioSwitch.Play("footsteps");
		this.ApplyShake(0.5f);
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x00059054 File Offset: 0x00057254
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

	// Token: 0x06000EF2 RID: 3826 RVA: 0x00059113 File Offset: 0x00057313
	public void PlaySmashAudio()
	{
		this.m_AudioSwitch.Play("pound");
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x00059125 File Offset: 0x00057325
	protected override void OnDisposed()
	{
		if (this.m_InkSequence != null)
		{
			this.m_InkSequence.Kill(false);
			this.m_InkSequence = null;
		}
		this.m_AudioSwitch = null;
		base.OnDisposed();
	}

	// Token: 0x04000C9A RID: 3226
	[Header("AI References")]
	[SerializeField]
	private Transform m_KneeTransform;

	// Token: 0x04000C9B RID: 3227
	[SerializeField]
	private LayerMask m_ObstructionLayers;

	// Token: 0x04000C9C RID: 3228
	[Header("General References")]
	[SerializeField]
	private Animator m_AnimationController;

	// Token: 0x04000C9D RID: 3229
	[SerializeField]
	private float m_CameraShakeDistance = 30f;

	// Token: 0x04000C9E RID: 3230
	[SerializeField]
	private float m_GravityMiultiplier;

	// Token: 0x04000C9F RID: 3231
	[Header("Attack")]
	[SerializeField]
	private WeaponInfo m_FistWeaponInfo;

	// Token: 0x04000CA0 RID: 3232
	[SerializeField]
	private LayerMask m_AttackableLayers;

	// Token: 0x04000CA1 RID: 3233
	[SerializeField]
	private ParticleSystem m_dustCloud;

	// Token: 0x04000CA2 RID: 3234
	[Header("Guts")]
	[SerializeField]
	private Collider m_GutsCollider;

	// Token: 0x04000CA3 RID: 3235
	[SerializeField]
	private ParticleSystem[] m_HitInk;

	// Token: 0x04000CA4 RID: 3236
	[Header("Reveal Objects")]
	[SerializeField]
	private Animator m_CartRevealAnimator;

	// Token: 0x04000CA5 RID: 3237
	[SerializeField]
	private Transform m_RevealPosition;

	// Token: 0x04000CA6 RID: 3238
	[SerializeField]
	private Transform m_CartParentTransform;

	// Token: 0x04000CA7 RID: 3239
	[SerializeField]
	private Transform m_PlayerLandPoint;

	// Token: 0x04000CA8 RID: 3240
	[SerializeField]
	private Transform m_BorisWarpPoint;

	// Token: 0x04000CA9 RID: 3241
	[SerializeField]
	private DestructibleObject m_CartDestroy;

	// Token: 0x04000CAA RID: 3242
	[Header("[==PHASE 1==]")]
	[SerializeField]
	private float m_ChargeSpeed = 20f;

	// Token: 0x04000CAB RID: 3243
	[SerializeField]
	private float m_ChargeCooldown = 5f;

	// Token: 0x04000CAC RID: 3244
	[Header("[==PHASE 2==]")]
	[SerializeField]
	private float m_JumpForwardForce = 20f;

	// Token: 0x04000CAD RID: 3245
	[SerializeField]
	private float m_JumpPower = 30f;

	// Token: 0x04000CAE RID: 3246
	[SerializeField]
	private float m_JumpCooldown = 5f;

	// Token: 0x04000CAF RID: 3247
	[Header("[==PHASE 3==]")]
	[SerializeField]
	private GameObject m_ThrowableCartObject;

	// Token: 0x04000CB0 RID: 3248
	[SerializeField]
	private Transform m_ThrowLocation;

	// Token: 0x04000CB1 RID: 3249
	[SerializeField]
	private Transform m_GrabLocation;

	// Token: 0x04000CB2 RID: 3250
	[SerializeField]
	private Transform m_GrabHand;

	// Token: 0x04000CB3 RID: 3251
	[SerializeField]
	private Transform[] m_CartPath;

	// Token: 0x04000CB4 RID: 3252
	[Header("Animation Clips")]
	[SerializeField]
	private AnimationClip m_Anim_Walk;

	// Token: 0x04000CB5 RID: 3253
	[SerializeField]
	private AnimationClip m_Anim_BattleDeath;

	// Token: 0x04000CB6 RID: 3254
	[SerializeField]
	private AnimationClip m_Anim_Reveal;

	// Token: 0x04000CB7 RID: 3255
	[SerializeField]
	private AnimationClip m_Anim_Attack1;

	// Token: 0x04000CB8 RID: 3256
	[SerializeField]
	private AnimationClip m_Anim_Attack2;

	// Token: 0x04000CB9 RID: 3257
	[SerializeField]
	private AnimationClip m_Anim_Charge;

	// Token: 0x04000CBA RID: 3258
	[SerializeField]
	private AnimationClip m_Anim_JumpStart;

	// Token: 0x04000CBB RID: 3259
	[SerializeField]
	private AnimationClip m_Anim_GroundPound;

	// Token: 0x04000CBC RID: 3260
	[SerializeField]
	private AnimationClip m_Anim_PickupCart;

	// Token: 0x04000CBD RID: 3261
	[SerializeField]
	private AnimationClip m_Anim_ThrowCart;

	// Token: 0x04000CBE RID: 3262
	[SerializeField]
	private AnimationClip m_Anim_ThrowWalk;

	// Token: 0x04000CBF RID: 3263
	[Header("Doors")]
	[SerializeField]
	private Transform m_SmashDoorPosition;

	// Token: 0x04000CC0 RID: 3264
	[Header("Easter Egg Objects")]
	[SerializeField]
	private GameObject m_Bone;

	// Token: 0x04000CC1 RID: 3265
	private CharacterController m_CharacterController;

	// Token: 0x04000CC2 RID: 3266
	private Transform m_MoveToTargetTransform;

	// Token: 0x04000CC3 RID: 3267
	private Transform m_CartObjectToParent;

	// Token: 0x04000CC4 RID: 3268
	private bool m_DoingSpecialAttack;

	// Token: 0x04000CC5 RID: 3269
	private float m_SpecialAttackCooldown = 5f;

	// Token: 0x04000CC6 RID: 3270
	private int m_SpecialAttackCount;

	// Token: 0x04000CC7 RID: 3271
	private bool m_DidJump;

	// Token: 0x04000CC8 RID: 3272
	private float m_ChargeSafetyTimer;

	// Token: 0x04000CC9 RID: 3273
	public bool CanSpawnInk = true;

	// Token: 0x04000CCA RID: 3274
	private bool m_IsTired;

	// Token: 0x04000CCB RID: 3275
	private Sequence m_InkSequence;

	// Token: 0x04000CCC RID: 3276
	private S13Switch m_AudioSwitch;

	// Token: 0x04000CCD RID: 3277
	private float m_AvoidanceCooldownTime = 0.5f;

	// Token: 0x04000CCE RID: 3278
	private float m_AvoidanceDistance = 4f;

	// Token: 0x04000CCF RID: 3279
	private Vector3 m_TrackObjectPosition;

	// Token: 0x04000CD0 RID: 3280
	protected Action m_WaitCallback;

	// Token: 0x04000CD1 RID: 3281
	private float m_WaitTimer;

	// Token: 0x04000CD2 RID: 3282
	private bool m_IsCartPickedUp;

	// Token: 0x04000CD3 RID: 3283
	private GameObject m_ActiveCart;

	// Token: 0x04000CD4 RID: 3284
	private GameObject m_GrabbedObject;

	// Token: 0x04000CD5 RID: 3285
	private bool m_CartRestocked = true;

	// Token: 0x04000CD6 RID: 3286
	private Vector3 m_MoveDir;

	// Token: 0x04000CD7 RID: 3287
	private Vector3 m_GravityPower;

	// Token: 0x04000CD8 RID: 3288
	private BruteBorisAi.BorisThought CurrentPhase = BruteBorisAi.BorisThought.PHASE1;

	// Token: 0x04000CD9 RID: 3289
	private BruteBorisAi.BorisThought CurrentThought;

	// Token: 0x04000CDA RID: 3290
	private BruteBorisAi.BorisThought PreviousThought;

	// Token: 0x04000CDB RID: 3291
	private float m_TurnSpeed = 5f;

	// Token: 0x04000CDC RID: 3292
	private bool m_IsDoingPickupAnimation;

	// Token: 0x04000CDD RID: 3293
	private Sequence m_CartRestockSequence;

	// Token: 0x04000CDE RID: 3294
	private bool m_HasSmashedDoor;

	// Token: 0x04000CDF RID: 3295
	private bool m_LockPhysics;

	// Token: 0x04000CE0 RID: 3296
	private AudioClip m_RumbleClip;

	// Token: 0x04000CE1 RID: 3297
	private AudioObject m_RumbleAudio;

	// Token: 0x0200056D RID: 1389
	public enum BorisThought
	{
		// Token: 0x040021C9 RID: 8649
		NONE,
		// Token: 0x040021CA RID: 8650
		PHASE1,
		// Token: 0x040021CB RID: 8651
		PHASE2,
		// Token: 0x040021CC RID: 8652
		PHASE3,
		// Token: 0x040021CD RID: 8653
		SMASH
	}
}
