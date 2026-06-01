using System;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

// Token: 0x02000143 RID: 323
[Serializable]
public class CharacterLook : TMGAbstractDisposable
{
	// Token: 0x1700012B RID: 299
	// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x0005B6E8 File Offset: 0x000598E8
	// (set) Token: 0x06000FB5 RID: 4021 RVA: 0x0005B6F0 File Offset: 0x000598F0
	public bool hasHorizontalLock { get; private set; }

	// Token: 0x06000FB6 RID: 4022 RVA: 0x0005B6F9 File Offset: 0x000598F9
	public void Init(Transform character)
	{
		this.ResetRotation(character);
		this.m_InitialVerticalClamp = this.m_VerticalClamp;
	}

	// Token: 0x06000FB7 RID: 4023 RVA: 0x0005B70E File Offset: 0x0005990E
	public void Init(Transform character, Transform camera)
	{
		this.ResetRotation(character, camera);
		this.m_InitialVerticalClamp = this.m_VerticalClamp;
	}

	// Token: 0x06000FB8 RID: 4024 RVA: 0x0005B724 File Offset: 0x00059924
	public void ForceRotation(Quaternion rotation)
	{
		this.m_CharacterTargetRotation = rotation;
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x0005B72D File Offset: 0x0005992D
	public void ForceCameraRotation(Quaternion rotation)
	{
		this.m_CameraTargetRotation = rotation;
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x0005B738 File Offset: 0x00059938
	public void GetInput()
	{
		float num2;
		if (GameManager.Instance.HasController)
		{
			float num = -0.4f;
			if (this.turnSpeedBoostTimer > 0.3f)
			{
				num = 0f;
			}
			num2 = PlayerInput.LookX(num);
			if (Mathf.Abs(num2) > 0.1f)
			{
				this.turnSpeedBoostTimer += Time.deltaTime;
			}
			else
			{
				this.turnSpeedBoostTimer = 0f;
			}
		}
		else
		{
			num2 = PlayerInput.LookX(0f);
		}
		this.m_InputX = num2 * this.m_Sensitivity;
		this.m_InputY = -PlayerInput.LookY(0f) * this.m_Sensitivity;
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x0005B7D6 File Offset: 0x000599D6
	public void Rotation(Transform character)
	{
		this.Rotation(character, null, true);
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x0005B7E1 File Offset: 0x000599E1
	public void Rotation(Transform character, bool hasGravity)
	{
		this.Rotation(character, null, hasGravity);
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x0005B7EC File Offset: 0x000599EC
	public void Rotation(Transform character, params Transform[] cameras)
	{
		for (int i = 0; i < cameras.Length; i++)
		{
			if (cameras[i])
			{
				this.Rotation(character, cameras[i], true);
			}
		}
	}

	// Token: 0x06000FBE RID: 4030 RVA: 0x0005B81C File Offset: 0x00059A1C
	public void Rotation(Transform character, Transform camera)
	{
		this.Rotation(character, camera, true);
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x0005B828 File Offset: 0x00059A28
	public void Rotation(Transform character, Transform camera, bool hasGravity)
	{
		if (!this.IsNullRotation(this.m_InputX, this.m_InputY))
		{
			if (hasGravity)
			{
				this.m_CharacterTargetRotation *= Quaternion.Euler(0f, this.m_InputX, 0f);
				if (this.hasHorizontalLock)
				{
					this.m_CharacterTargetRotation = this.ClampRotationYAxis(this.m_CharacterTargetRotation, -this.m_HorizontalClamp, this.m_HorizontalClamp);
				}
				character.localRotation = this.m_CharacterTargetRotation;
				if (camera)
				{
					this.m_CameraTargetRotation *= Quaternion.Euler(this.m_InputY, 0f, 0f);
					if (this.m_ClampVerticalRotation)
					{
						this.m_CameraTargetRotation = this.ClampRotationXAxis(this.m_CameraTargetRotation, -this.m_VerticalClamp, this.m_VerticalClamp);
					}
					camera.localRotation = this.m_CameraTargetRotation;
					Vector3 localEulerAngles = camera.localEulerAngles;
					localEulerAngles.z = 0f;
					camera.localEulerAngles = localEulerAngles;
				}
			}
			else
			{
				this.m_CharacterTargetRotation *= Quaternion.Euler(this.m_InputY, this.m_InputX, 0f);
				character.localRotation = this.m_CharacterTargetRotation;
			}
		}
		else
		{
			character.localRotation = this.m_CharacterTargetRotation;
			if (camera)
			{
				camera.localRotation = this.m_CameraTargetRotation;
			}
		}
		this.UpdateCursorLock();
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x0005B988 File Offset: 0x00059B88
	public void SmoothLook(Transform character, Transform camera, Vector3 newDirection)
	{
		Quaternion quaternion = Quaternion.LookRotation(newDirection);
		character.localRotation = Quaternion.Lerp(character.rotation, quaternion, 2f * Time.deltaTime);
		Vector3 vector = new Vector3(0f, character.localEulerAngles.y, 0f);
		character.localEulerAngles = vector;
		camera.localRotation = Quaternion.Lerp(camera.rotation, quaternion, 2f * Time.deltaTime);
		Quaternion quaternion2 = camera.localRotation;
		quaternion2 = this.ClampRotationXAxis(quaternion2, -this.m_VerticalClamp, this.m_VerticalClamp);
		quaternion2 = this.ClampRotationYAxis(quaternion2, -this.m_HorizontalClamp, this.m_HorizontalClamp);
		camera.localRotation = quaternion2;
		Vector3 localEulerAngles = camera.localEulerAngles;
		localEulerAngles.z = 0f;
		camera.localEulerAngles = localEulerAngles;
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x0005BA4B File Offset: 0x00059C4B
	public void ResetRotation(Transform character)
	{
		this.ResetRotation(character, null);
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x0005BA55 File Offset: 0x00059C55
	public void ResetRotation(Transform character, Transform camera)
	{
		this.m_CharacterTargetRotation = character.localRotation;
		if (camera)
		{
			this.m_CameraTargetRotation = camera.localRotation;
		}
	}

	// Token: 0x06000FC3 RID: 4035 RVA: 0x0005BA77 File Offset: 0x00059C77
	public void ResetVerticalClamp()
	{
		this.m_VerticalClamp = this.m_InitialVerticalClamp;
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x0005BA85 File Offset: 0x00059C85
	public void SetVerticalClamp(float clamp)
	{
		this.m_VerticalClamp = clamp;
	}

	// Token: 0x06000FC5 RID: 4037 RVA: 0x0005BA8E File Offset: 0x00059C8E
	public void SetHorizontalClamp(float clamp)
	{
		this.m_HorizontalClamp = clamp;
	}

	// Token: 0x06000FC6 RID: 4038 RVA: 0x0005BA97 File Offset: 0x00059C97
	public void HorizontalClampSetActive(bool active)
	{
		this.hasHorizontalLock = active;
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x0005BAA0 File Offset: 0x00059CA0
	public void UpdateCursorLock()
	{
		this.InternalLockUpdate();
	}

	// Token: 0x06000FC8 RID: 4040 RVA: 0x0005BAA8 File Offset: 0x00059CA8
	private void InternalLockUpdate()
	{
		Cursor.lockState = CursorLockMode.Locked;
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x0005BAB0 File Offset: 0x00059CB0
	private bool IsNullRotation(float horizontal, float vertical)
	{
		if (horizontal == 0f && vertical == 0f)
		{
			return true;
		}
		if (!this.m_IsRotationInitialized)
		{
			this.m_IsRotationInitialized = true;
			return true;
		}
		return false;
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x0005BAD8 File Offset: 0x00059CD8
	private Quaternion ClampRotationXAxis(Quaternion _quaternion, float minimum, float maximum)
	{
		_quaternion.x /= _quaternion.w;
		_quaternion.y /= _quaternion.w;
		_quaternion.z /= _quaternion.w;
		_quaternion.w = 1f;
		float num = 114.59156f * Mathf.Atan(_quaternion.x);
		num = Mathf.Clamp(num, minimum, maximum);
		_quaternion.x = Mathf.Tan(0.008726646f * num);
		return _quaternion;
	}

	// Token: 0x06000FCB RID: 4043 RVA: 0x0005BB54 File Offset: 0x00059D54
	private Quaternion ClampRotationYAxis(Quaternion _quaternion, float minimum, float maximum)
	{
		_quaternion.x /= _quaternion.w;
		_quaternion.y /= _quaternion.w;
		_quaternion.z /= _quaternion.w;
		_quaternion.w = 1f;
		float num = 114.59156f * Mathf.Atan(_quaternion.y);
		num = Mathf.Clamp(num, minimum, maximum);
		_quaternion.y = Mathf.Tan(0.008726646f * num);
		return _quaternion;
	}

	// Token: 0x06000FCC RID: 4044 RVA: 0x0005BBCF File Offset: 0x00059DCF
	public void SetSensitivity(float sensitivity)
	{
		this.m_Sensitivity = sensitivity * 5f;
	}

	// Token: 0x06000FCD RID: 4045 RVA: 0x0005BBDE File Offset: 0x00059DDE
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000D4F RID: 3407
	[SerializeField]
	private float m_Sensitivity = 3f;

	// Token: 0x04000D50 RID: 3408
	[SerializeField]
	private bool m_ClampVerticalRotation = true;

	// Token: 0x04000D51 RID: 3409
	[SerializeField]
	private float m_VerticalClamp = 85f;

	// Token: 0x04000D52 RID: 3410
	private Quaternion m_CharacterTargetRotation;

	// Token: 0x04000D53 RID: 3411
	private Quaternion m_CameraTargetRotation;

	// Token: 0x04000D54 RID: 3412
	private bool m_IsRotationInitialized;

	// Token: 0x04000D56 RID: 3414
	private float m_HorizontalClamp;

	// Token: 0x04000D57 RID: 3415
	private float m_InitialVerticalClamp;

	// Token: 0x04000D58 RID: 3416
	private float turnSpeedBoostTimer;

	// Token: 0x04000D59 RID: 3417
	private float m_InputX;

	// Token: 0x04000D5A RID: 3418
	private float m_InputY;
}
