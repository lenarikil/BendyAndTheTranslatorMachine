using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

// Token: 0x02000144 RID: 324
public class PlayerController : TMGMonoBehaviour
{
	// Token: 0x14000072 RID: 114
	// (add) Token: 0x06000FCF RID: 4047 RVA: 0x0005BC0C File Offset: 0x00059E0C
	// (remove) Token: 0x06000FD0 RID: 4048 RVA: 0x0005BC44 File Offset: 0x00059E44
	public event EventHandler OnSeeingToolActive;

	// Token: 0x14000073 RID: 115
	// (add) Token: 0x06000FD1 RID: 4049 RVA: 0x0005BC7C File Offset: 0x00059E7C
	// (remove) Token: 0x06000FD2 RID: 4050 RVA: 0x0005BCB4 File Offset: 0x00059EB4
	public event EventHandler OnDeath;

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x0005BCE9 File Offset: 0x00059EE9
	public CharacterController CharacterController
	{
		get
		{
			return this.m_CharacterController;
		}
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x0005BCF1 File Offset: 0x00059EF1
	public Transform HeadContainer
	{
		get
		{
			return this.m_HeadContainer;
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x0005BCF9 File Offset: 0x00059EF9
	public Transform CameraParent
	{
		get
		{
			return this.m_CameraContainer;
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x0005BD01 File Offset: 0x00059F01
	public Transform WeaponParent
	{
		get
		{
			return this.m_WeaponParent;
		}
	}

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0005BD09 File Offset: 0x00059F09
	// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0005BD11 File Offset: 0x00059F11
	public bool isLocked { get; private set; }

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0005BD1A File Offset: 0x00059F1A
	public bool useGravity
	{
		get
		{
			return this.m_EnableGravity;
		}
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06000FDA RID: 4058 RVA: 0x0005BD22 File Offset: 0x00059F22
	// (set) Token: 0x06000FDB RID: 4059 RVA: 0x0005BD2A File Offset: 0x00059F2A
	public bool isSlowed { get; private set; }

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x06000FDC RID: 4060 RVA: 0x0005BD33 File Offset: 0x00059F33
	// (set) Token: 0x06000FDD RID: 4061 RVA: 0x0005BD3B File Offset: 0x00059F3B
	public bool isMoveLocked { get; private set; }

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x06000FDE RID: 4062 RVA: 0x0005BD44 File Offset: 0x00059F44
	// (set) Token: 0x06000FDF RID: 4063 RVA: 0x0005BD4C File Offset: 0x00059F4C
	public bool canJump { get; private set; }

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x0005BD55 File Offset: 0x00059F55
	// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x0005BD5D File Offset: 0x00059F5D
	public bool canCameraSway { get; private set; }

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0005BD66 File Offset: 0x00059F66
	// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x0005BD6E File Offset: 0x00059F6E
	public bool canRun { get; private set; }

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x0005BD77 File Offset: 0x00059F77
	// (set) Token: 0x06000FE5 RID: 4069 RVA: 0x0005BD7F File Offset: 0x00059F7F
	public bool isSeeingToolActive { get; private set; }

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x0005BD88 File Offset: 0x00059F88
	// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x0005BD90 File Offset: 0x00059F90
	public CombatStatus CurrentStatus { get; private set; }

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x0005BD99 File Offset: 0x00059F99
	// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x0005BDA1 File Offset: 0x00059FA1
	public float CurrentSpeed { get; private set; }

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x06000FEA RID: 4074 RVA: 0x0005BDAA File Offset: 0x00059FAA
	public FootstepTypes CurrentFootstepType
	{
		get
		{
			return this.m_PlayerFootsteps.CurrentFootstepType;
		}
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x0005BDB8 File Offset: 0x00059FB8
	public override void Init()
	{
		base.Init();
		GameManager.Instance.Player = this;
		this.m_CharacterController = base.GetComponent<CharacterController>();
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this.m_OriginWalkSpeed = this.m_MoveSpeed;
		this.m_OriginRunSpeed = this.m_RunSpeed;
		this.CurrentStatus = CombatStatus.Idle;
		this.canJump = this.m_EnableJump;
		this.canRun = this.m_EnableRun;
		this.m_CameraMovement.Init(this.m_HeadContainer, this.m_CameraContainer);
		this.m_CameraFOV.Init(new Camera[]
		{
			GameManager.Instance.GameCamera.Camera,
			GameManager.Instance.GameCamera.WeaponCamera
		});
		this.m_PlayerLook.Init(base.transform, this.m_HeadContainer);
		this.m_Interaction.Init();
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x0005BE94 File Offset: 0x0005A094
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		List<FootstepsDataVO> list = new List<FootstepsDataVO>();
		list.Add(FootstepsDataVO.Create(FootstepTypes.WOOD, "step_wood"));
		list.Add(FootstepsDataVO.Create(FootstepTypes.WOOD_STAIRS, "step_wood"));
		list.Add(FootstepsDataVO.Create(FootstepTypes.INK, "step_wood"));
		list.Add(FootstepsDataVO.Create(FootstepTypes.INK_STAIRS, "step_wood"));
		list.Add(FootstepsDataVO.Create(FootstepTypes.INK_DEEP, "step_wood"));
		list.Add(FootstepsDataVO.Create(FootstepTypes.VENT, "vent"));
		list.Add(FootstepsDataVO.Create(FootstepTypes.DIRT, "step_dirt"));
		list.Add(FootstepsDataVO.Create(FootstepTypes.METAL, "step_metal"));
		list.Add(FootstepsDataVO.Create(FootstepTypes.TILE, "step_tile"));
		list.Add(FootstepsDataVO.Create(FootstepTypes.INK_DEEP, "step_water"));
		this.m_PlayerFootsteps.Init(list);
		this.m_HeadBob.Init(this.m_HeadContainer, this.m_PlayerFootsteps.StepInterval);
		GameManager.Instance.AudioManager.ListenerSetActive(false);
		DOTween.Sequence().InsertCallback(0.5f, delegate
		{
			this.m_LandingAudioBS = true;
		});
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x0005BFAC File Offset: 0x0005A1AC
	private void Update()
	{
		if (GameManager.Instance.isPaused)
		{
			this.m_IsPaused = true;
			return;
		}
		if (this.m_IsPaused)
		{
			DOTween.Sequence().InsertCallback(0.1f, delegate
			{
				this.m_IsPaused = false;
			});
			return;
		}
		if (GameManager.Instance.isPaused)
		{
			return;
		}
		this.m_PlayerLook.GetInput();
		if (GameManager.Instance.PlayerSettings.ToggleRun && PlayerInput.RunDown())
		{
			this.m_ToggleRun = !this.m_ToggleRun;
		}
		if (this.m_CharacterController.isGrounded && !this.m_JumpInput && this.m_EnableJump && this.canJump && !this.isLocked && !this.isMoveLocked)
		{
			this.m_JumpInput = PlayerInput.Jump();
		}
		this.m_Interaction.UpdateInteraction(this.m_CameraContainer.position, this.m_CameraContainer.forward);
		if (this.m_CanHaveSeeingTool && this.m_CharacterController.isGrounded && this.CurrentStatus != CombatStatus.Hiding && !this.isLocked && this.m_IsSeeingToolEnabled && PlayerInput.SeeingTool())
		{
			this.isSeeingToolActive = !this.isSeeingToolActive;
			this.UseSeeingTool(this.isSeeingToolActive);
		}
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x0005C0E4 File Offset: 0x0005A2E4
	private void FixedUpdate()
	{
		if (GameManager.Instance.isPaused)
		{
			this.m_IsPaused = true;
			return;
		}
		if (this.m_IsPaused)
		{
			DOTween.Sequence().InsertCallback(0.1f, delegate
			{
				this.m_IsPaused = false;
			});
			return;
		}
		float num = 0f;
		float num2 = 10f;
		this.GetInput(out num);
		this.CurrentSpeed = num;
		this.CheckGrounding();
		if (this.m_CharacterController.isGrounded)
		{
			num2 = 60f;
		}
		if (!this.isMoveLocked)
		{
			this.Move(this.CurrentSpeed);
			if (this.m_ExternalForce.magnitude > 0f)
			{
				if (this.m_CharacterController.enabled)
				{
					this.m_CharacterController.Move(this.m_ExternalForce * Time.fixedDeltaTime);
				}
				this.m_ExternalForce = Vector3.MoveTowards(this.m_ExternalForce, Vector3.zero, 3f * Time.fixedDeltaTime * num2);
			}
		}
		if (this.isSeeingToolActive)
		{
			this.m_HeadBob.UpdateCameraPosition(0f, 0f);
		}
		this.GetRotations();
		this.m_PlayerLook.UpdateCursorLock();
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x0005C200 File Offset: 0x0005A400
	private void GetRotations()
	{
		if (this.canCameraSway)
		{
			this.m_CameraMovement.Sway(this.m_HeadContainer);
		}
		if (!this.isLocked)
		{
			this.m_PlayerLook.Rotation(base.transform, new Transform[] { this.m_HeadContainer, this.m_HandContainer });
		}
		if (this.m_CharacterController.isGrounded && !this.m_PreviouslyGrounded && this.m_LandingAudioBS)
		{
			base.StartCoroutine(this.m_HeadBob.DoJumpBob());
			this.m_PlayerFootsteps.PlayLandAudio();
			this.m_ExternalForce = Vector3.zero;
		}
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x0005C29C File Offset: 0x0005A49C
	private void GetInput(out float speed)
	{
		if (this.isLocked)
		{
			speed = 0f;
			return;
		}
		float num = PlayerInput.MoveX() * 0.8f;
		float num2 = PlayerInput.MoveY();
		if (num2 > 0f)
		{
			if (GameManager.Instance.PlayerSettings.ToggleRun)
			{
				this.m_IsRunning = this.m_EnableRun && this.m_ToggleRun;
			}
			else
			{
				this.m_IsRunning = this.m_EnableRun && PlayerInput.Run();
			}
		}
		else
		{
			if (!this.m_CanMoveBack)
			{
				num2 = 0f;
			}
			this.m_IsRunning = false;
		}
		speed = (this.m_IsRunning ? this.m_RunSpeed : this.m_MoveSpeed);
		if (this.isSlowed)
		{
			speed = this.m_SlowedMoveSpeed;
			this.m_IsRunning = false;
		}
		else if (!this.canRun)
		{
			speed = this.m_MoveSpeed;
			this.m_IsRunning = false;
		}
		this.m_Input = new Vector2(num, num2);
		if (this.m_Input.magnitude > 1f)
		{
			this.m_Input.Normalize();
		}
		if (num2 < 0f)
		{
			speed *= 0.75f;
		}
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x0005C3B0 File Offset: 0x0005A5B0
	private void CheckGrounding()
	{
		if (this.m_CharacterController.isGrounded && !this.m_PreviouslyGrounded && this.m_GravityPower <= 0f)
		{
			this.m_GravityPower = -this.m_StickToGroundForce;
		}
		this.m_PreviouslyGrounded = this.m_CharacterController.isGrounded;
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x0005C400 File Offset: 0x0005A600
	private void Move(float speed)
	{
		Vector3 vector = base.transform.forward * this.m_Input.y + base.transform.right * this.m_Input.x;
		float num = Vector3.Angle(Vector3.up, this.m_GroundNormal);
		bool flag = num < this.m_CharacterController.slopeLimit || num > 85f;
		this.m_MoveDir.x = vector.x * speed;
		this.m_MoveDir.z = vector.z * speed;
		if (!flag)
		{
			this.m_MoveDir.x = this.m_MoveDir.x + (1f - this.m_GroundNormal.y) * this.m_GroundNormal.x * (speed / 2f);
			this.m_MoveDir.z = this.m_MoveDir.z + (1f - this.m_GroundNormal.y) * this.m_GroundNormal.z * (speed / 2f);
		}
		this.m_GroundNormal = Vector3.up;
		if (this.m_CharacterController.isGrounded)
		{
			if (this.m_JumpInput && flag)
			{
				this.m_GravityPower = this.m_JumpSpeed;
				this.m_PlayerFootsteps.PlayJumpAudio();
			}
			this.m_JumpInput = false;
		}
		else if (this.m_EnableGravity)
		{
			this.m_GravityPower += Physics.gravity.y * this.m_GravityMultiplier * Time.fixedDeltaTime;
		}
		if (this.m_CharacterController.enabled)
		{
			this.m_CharacterController.Move(this.m_MoveDir * Time.fixedDeltaTime + Vector3.up * this.m_GravityPower);
		}
		if (this.m_CharacterController.isGrounded)
		{
			float magnitude = this.m_CharacterController.velocity.magnitude;
			FootstepTypes footstepTypes = FootstepTypes.WOOD;
			Vector3 position = base.transform.position;
			position.y += this.m_CharacterController.bounds.extents.y - 0.1f;
			RaycastHit raycastHit;
			if (Physics.Raycast(position, Vector3.down, out raycastHit, this.m_CharacterController.height + 1f, ~(1 << LayerMask.NameToLayer("Player"))))
			{
				if (raycastHit.collider.CompareTag("Ink"))
				{
					footstepTypes = FootstepTypes.INK;
				}
				else if (raycastHit.collider.CompareTag("DeepInk"))
				{
					footstepTypes = FootstepTypes.INK_DEEP;
				}
				else if (raycastHit.collider.CompareTag("Stairs"))
				{
					footstepTypes = FootstepTypes.WOOD_STAIRS;
				}
				else if (raycastHit.collider.CompareTag("StairsInk"))
				{
					footstepTypes = FootstepTypes.INK_STAIRS;
				}
				else if (raycastHit.collider.CompareTag("Vent"))
				{
					footstepTypes = FootstepTypes.VENT;
				}
				else if (raycastHit.collider.CompareTag("Dirt"))
				{
					footstepTypes = FootstepTypes.DIRT;
				}
				else if (raycastHit.collider.CompareTag("Metal"))
				{
					footstepTypes = FootstepTypes.METAL;
				}
				else if (raycastHit.collider.CompareTag("Tile"))
				{
					footstepTypes = FootstepTypes.TILE;
				}
			}
			this.m_PlayerFootsteps.SetFootstepType(footstepTypes);
			this.m_PlayerFootsteps.ProgressStepCycle(magnitude, speed);
			this.m_HeadBob.UpdateCameraPosition(magnitude, speed);
			this.m_CameraFOV.UpdateVOD(magnitude, speed, this.m_IsRunning);
		}
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x0005C744 File Offset: 0x0005A944
	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		this.m_GroundNormal = hit.normal;
		if (hit.gameObject.isStatic)
		{
			return;
		}
		Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
		if (!attachedRigidbody || attachedRigidbody.isKinematic)
		{
			return;
		}
		Vector3 vector = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
		attachedRigidbody.velocity = vector * 2f;
		this.m_ExternalForce = Vector3.zero;
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x0005C7C6 File Offset: 0x0005A9C6
	public void AddForce(Vector3 force)
	{
		this.m_ExternalForce += force;
	}

	// Token: 0x06000FF5 RID: 4085 RVA: 0x0005C7DC File Offset: 0x0005A9DC
	public void EquipWeapon()
	{
		this.m_Interaction.HasWeapon = true;
		if (this.WeaponGameObject)
		{
			BaseWeapon component = this.WeaponGameObject.GetComponent<BaseWeapon>();
			if (component)
			{
				component.CleanEquip();
			}
		}
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x0005C81C File Offset: 0x0005AA1C
	public void UnEquipWeapon()
	{
		this.m_Interaction.HasWeapon = false;
		if (this.WeaponGameObject)
		{
			BaseWeapon component = this.WeaponGameObject.GetComponent<BaseWeapon>();
			if (component)
			{
				component.UnEquip();
			}
		}
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x0005C85C File Offset: 0x0005AA5C
	public void EnableSeeingTool(bool active)
	{
		this.m_IsSeeingToolEnabled = active;
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x0005C865 File Offset: 0x0005AA65
	public void AllowSeeingTool(bool active)
	{
		this.m_CanHaveSeeingTool = active;
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x0005C870 File Offset: 0x0005AA70
	public void UseSeeingTool(bool active)
	{
		if (active && this.isMoveLocked)
		{
			this.isSeeingToolActive = !this.isSeeingToolActive;
			return;
		}
		this.m_SeeingToolSequence.Kill(false);
		this.m_SeeingToolSequence = DOTween.Sequence();
		float num = 0f;
		if (active)
		{
			this.OnSeeingToolActive.Send(this);
			this.SetInteraction(false);
			GameManager.Instance.HideCrosshair();
			this.m_SeeingTool.localPosition = new Vector3(0f, -5f, 0f);
			if (this.WeaponGameObject)
			{
				this.m_SeeingToolSequence.Insert(num, this.WeaponGameObject.transform.DOLocalMoveY(-5f, 0.4f, false).SetEase(Ease.InQuad));
				num += 0.35f;
				this.m_SeeingToolSequence.InsertCallback(num, delegate
				{
					this.WeaponGameObject.SetActive(false);
					this.m_SeeingTool.gameObject.SetActive(true);
				});
			}
			else
			{
				this.m_SeeingTool.gameObject.SetActive(true);
			}
			this.m_SeeingToolSequence.Insert(num, this.m_SeeingTool.DOLocalMoveY(0f, 0.4f, false).SetEase(Ease.OutQuad));
			S13AudioManager.Instance.InvokeEvent("evt_seeing_tool_on", 0f);
			return;
		}
		this.m_SeeingToolSequence.Insert(num, this.m_SeeingTool.DOLocalMoveY(-5f, 0.4f, false).SetEase(Ease.InQuad));
		num += 0.4f;
		this.m_SeeingToolSequence.InsertCallback(num, delegate
		{
			this.m_SeeingTool.gameObject.SetActive(false);
			if (this.WeaponGameObject)
			{
				this.WeaponGameObject.SetActive(true);
			}
			this.SetInteraction(true);
			GameManager.Instance.ShowCrosshair();
		});
		if (this.WeaponGameObject)
		{
			this.m_SeeingToolSequence.Insert(num, this.WeaponGameObject.transform.DOLocalMoveY(0f, 0.4f, false).SetEase(Ease.OutQuad));
		}
		S13AudioManager.Instance.InvokeEvent("evt_seeing_tool_off", 0f);
	}

	// Token: 0x06000FFA RID: 4090 RVA: 0x0005CA40 File Offset: 0x0005AC40
	public void ForceHideSeeingTool(bool justHide = false)
	{
		this.isSeeingToolActive = false;
		Vector3 localPosition = this.m_SeeingTool.localPosition;
		localPosition.y = -5f;
		this.m_SeeingTool.localPosition = localPosition;
		this.m_SeeingTool.gameObject.SetActive(false);
		if (this.WeaponGameObject)
		{
			Vector3 localPosition2 = this.WeaponGameObject.transform.localPosition;
			localPosition2.y = 0f;
			this.WeaponGameObject.transform.localPosition = localPosition2;
		}
		if (!justHide)
		{
			this.SetInteraction(true);
			this.SetLockedMovement(false);
		}
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x0005CAD8 File Offset: 0x0005ACD8
	public void GoToAndLookAt(Transform target)
	{
		base.transform.position = target.position;
		Vector3 zero = Vector3.zero;
		zero.x = target.eulerAngles.x;
		Vector3 zero2 = Vector3.zero;
		zero2.y = target.localEulerAngles.y;
		this.LookRotation(Quaternion.Euler(zero2), Quaternion.Euler(zero));
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x0005CB38 File Offset: 0x0005AD38
	public void LookRotation(Quaternion playerRotation)
	{
		this.m_PlayerLook.ForceRotation(playerRotation);
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x0005CB46 File Offset: 0x0005AD46
	public void LookRotation(Quaternion playerRotation, Quaternion cameraRotation)
	{
		this.m_PlayerLook.ForceRotation(playerRotation);
		this.m_PlayerLook.ForceCameraRotation(cameraRotation);
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x0005CB60 File Offset: 0x0005AD60
	public void LockRotation(float x, float y)
	{
		this.m_PlayerLook.HorizontalClampSetActive(true);
		this.m_PlayerLook.SetHorizontalClamp(x);
		this.m_PlayerLook.SetVerticalClamp(y);
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x0005CB86 File Offset: 0x0005AD86
	public void UnlockRotation()
	{
		this.m_PlayerLook.HorizontalClampSetActive(false);
		this.m_PlayerLook.ResetVerticalClamp();
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x0005CB9F File Offset: 0x0005AD9F
	public void SetInteraction(bool active)
	{
		this.m_Interaction.SetActive(active);
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x0005CBAD File Offset: 0x0005ADAD
	public void SetSensitivity(float value)
	{
		this.m_PlayerLook.SetSensitivity(value);
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x0005CBBB File Offset: 0x0005ADBB
	public void SetLockedMovement(bool active)
	{
		this.isMoveLocked = active;
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x0005CBC4 File Offset: 0x0005ADC4
	public void SetLock(bool active, bool ignoreSeeingTool = false)
	{
		if (!ignoreSeeingTool)
		{
			this.ForceHideSeeingTool(true);
		}
		this.isLocked = active;
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x0005CBD7 File Offset: 0x0005ADD7
	public void SetSlowed(bool active)
	{
		this.isSlowed = active;
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x0005CBE0 File Offset: 0x0005ADE0
	public void SetInkSpeed(bool active)
	{
		this.m_MoveSpeed = (active ? this.m_InkWalkSpeed : this.m_OriginWalkSpeed);
		this.m_RunSpeed = (active ? this.m_InkRunSpeed : this.m_OriginRunSpeed);
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x0005CC10 File Offset: 0x0005AE10
	public void SetRun(bool active)
	{
		this.canRun = active;
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x0005CC19 File Offset: 0x0005AE19
	public void SetJump(bool active)
	{
		this.canJump = active;
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x0005CC22 File Offset: 0x0005AE22
	public void SetCollision(bool active)
	{
		this.m_CharacterController.enabled = active;
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x0005CC30 File Offset: 0x0005AE30
	public void SetCameraSway(bool active)
	{
		this.canCameraSway = active;
	}

	// Token: 0x0600100A RID: 4106 RVA: 0x0005CC39 File Offset: 0x0005AE39
	public void SetCombatStatus(CombatStatus playerStatus)
	{
		if (this.CurrentStatus == playerStatus)
		{
			return;
		}
		this.CurrentStatus = playerStatus;
	}

	// Token: 0x0600100B RID: 4107 RVA: 0x0005CC4C File Offset: 0x0005AE4C
	public void SetVent(bool active)
	{
		this.SetSlowed(active);
		this.m_HeadBob.CrawlSetActive(active);
		this.SetJump(!active);
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x0005CC6B File Offset: 0x0005AE6B
	public void SetFOVValue(float value, float duration)
	{
		this.m_CameraFOV.DOFov(value, duration);
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x0005CC7A File Offset: 0x0005AE7A
	public void SetActiveFOV(bool active)
	{
		this.m_CameraFOV.SetActiveFOV(active);
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x0005CC88 File Offset: 0x0005AE88
	public void PlayPickUpSound()
	{
		this.m_PlayerFootsteps.AudioSwitch.Play("pickup");
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x0005CC9F File Offset: 0x0005AE9F
	public void SetBackMovement(bool active)
	{
		this.m_CanMoveBack = active;
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x0005CCA8 File Offset: 0x0005AEA8
	public void PlayRespawnEffects()
	{
		S13AudioManager.Instance.InvokeEvent("evt_player_respawned", 0f);
		GameManager.Instance.AudioManager.Play("Audio/SFX/SFX_Respawn_01", AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Death.Play();
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x0005CCE1 File Offset: 0x0005AEE1
	public void Die()
	{
		this.SetCombatStatus(CombatStatus.None);
		S13AudioManager.Instance.InvokeEvent("evt_player_dead", 0f);
		this.OnDeath.Send(this);
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x0005CD0A File Offset: 0x0005AF0A
	protected override void OnDisposed()
	{
		GameManager.Instance.Player = null;
		base.OnDisposed();
	}

	// Token: 0x04000D5D RID: 3421
	[Header("Transforms")]
	[SerializeField]
	private Transform m_HeadContainer;

	// Token: 0x04000D5E RID: 3422
	[SerializeField]
	private Transform m_HandContainer;

	// Token: 0x04000D5F RID: 3423
	[SerializeField]
	private Transform m_WeaponParent;

	// Token: 0x04000D60 RID: 3424
	[SerializeField]
	private Transform m_CameraContainer;

	// Token: 0x04000D61 RID: 3425
	[SerializeField]
	private Transform m_SeeingTool;

	// Token: 0x04000D62 RID: 3426
	[Header("Movement Options")]
	[SerializeField]
	private float m_SlowedMoveSpeed = 4f;

	// Token: 0x04000D63 RID: 3427
	[SerializeField]
	private float m_MoveSpeed = 7f;

	// Token: 0x04000D64 RID: 3428
	[SerializeField]
	private float m_RunSpeed = 10f;

	// Token: 0x04000D65 RID: 3429
	[Header("Run Options")]
	[SerializeField]
	private bool m_EnableRun = true;

	// Token: 0x04000D66 RID: 3430
	[Header("Jump Options")]
	[SerializeField]
	private bool m_EnableJump = true;

	// Token: 0x04000D67 RID: 3431
	[SerializeField]
	private float m_JumpSpeed = 10f;

	// Token: 0x04000D68 RID: 3432
	[SerializeField]
	private List<AudioClip> m_JumpClips;

	// Token: 0x04000D69 RID: 3433
	[Header("Gravity")]
	[SerializeField]
	private bool m_EnableGravity = true;

	// Token: 0x04000D6A RID: 3434
	[SerializeField]
	private float m_StickToGroundForce = 10f;

	// Token: 0x04000D6B RID: 3435
	[SerializeField]
	private float m_GravityMultiplier = 3f;

	// Token: 0x04000D6C RID: 3436
	[Space]
	[SerializeField]
	private CharacterLook m_PlayerLook;

	// Token: 0x04000D6D RID: 3437
	[Space]
	[SerializeField]
	private CameraMovements m_CameraMovement;

	// Token: 0x04000D6E RID: 3438
	[Space]
	[SerializeField]
	private CameraFOV m_CameraFOV;

	// Token: 0x04000D6F RID: 3439
	[Space]
	[SerializeField]
	private CharacterFootsteps m_PlayerFootsteps;

	// Token: 0x04000D70 RID: 3440
	[Space]
	[SerializeField]
	private FirstPersonHeadBob m_HeadBob;

	// Token: 0x04000D71 RID: 3441
	[Space]
	[SerializeField]
	private InteractableInputController m_Interaction;

	// Token: 0x04000D72 RID: 3442
	[Space]
	[SerializeField]
	private PlayerDeath m_Death;

	// Token: 0x04000D73 RID: 3443
	public GameObject WeaponGameObject;

	// Token: 0x04000D74 RID: 3444
	public GameObject InactiveWeapon;

	// Token: 0x04000D7D RID: 3453
	private bool m_IsSeeingToolEnabled;

	// Token: 0x04000D7E RID: 3454
	private bool m_CanHaveSeeingTool;

	// Token: 0x04000D7F RID: 3455
	private CharacterController m_CharacterController;

	// Token: 0x04000D80 RID: 3456
	private Vector3 m_GroundNormal;

	// Token: 0x04000D81 RID: 3457
	private Vector2 m_Input;

	// Token: 0x04000D82 RID: 3458
	private Vector3 m_MoveDir = Vector3.zero;

	// Token: 0x04000D83 RID: 3459
	private float m_GravityPower;

	// Token: 0x04000D84 RID: 3460
	private Vector3 m_ExternalForce = Vector3.zero;

	// Token: 0x04000D85 RID: 3461
	private bool m_IsRunning;

	// Token: 0x04000D86 RID: 3462
	private bool m_CanMoveBack = true;

	// Token: 0x04000D87 RID: 3463
	private bool m_PreviouslyGrounded = true;

	// Token: 0x04000D88 RID: 3464
	private bool m_JumpInput;

	// Token: 0x04000D89 RID: 3465
	private float m_OriginWalkSpeed;

	// Token: 0x04000D8A RID: 3466
	private float m_OriginRunSpeed;

	// Token: 0x04000D8B RID: 3467
	private float m_InkWalkSpeed = 4f;

	// Token: 0x04000D8C RID: 3468
	private float m_InkRunSpeed = 7f;

	// Token: 0x04000D8D RID: 3469
	private bool m_LandingAudioBS;

	// Token: 0x04000D8E RID: 3470
	private bool m_ToggleRun;

	// Token: 0x04000D90 RID: 3472
	private Sequence m_SeeingToolSequence;

	// Token: 0x04000D91 RID: 3473
	private bool m_IsPaused;
}
