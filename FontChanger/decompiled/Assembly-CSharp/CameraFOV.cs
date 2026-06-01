using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000125 RID: 293
[Serializable]
public class CameraFOV : TMGAbstractDisposable
{
	// Token: 0x06000DD7 RID: 3543 RVA: 0x00052C65 File Offset: 0x00050E65
	public void Init(params Camera[] cameras)
	{
		if (!this.m_Active)
		{
			return;
		}
		this.m_Cameras = cameras;
		this.SetFOV(this.m_BaseFOV);
	}

	// Token: 0x06000DD8 RID: 3544 RVA: 0x00052C84 File Offset: 0x00050E84
	public void UpdateVOD(float magnitude, float speed, bool isRunning)
	{
		if (!this.m_Active)
		{
			return;
		}
		if (isRunning)
		{
			if (this.FOV >= this.m_RunFOV)
			{
				return;
			}
			this.SetFOV(this.DORun(magnitude + speed));
			return;
		}
		else
		{
			if (this.FOV <= this.m_BaseFOV)
			{
				return;
			}
			this.SetFOV(this.DOBase(magnitude + speed));
			return;
		}
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x00052CDA File Offset: 0x00050EDA
	private float DORun(float speed)
	{
		return this.FOV + this.m_TransitionSpeed;
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x00052CE9 File Offset: 0x00050EE9
	private float DOBase(float speed)
	{
		return this.FOV - this.m_TransitionSpeed;
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x00052CF8 File Offset: 0x00050EF8
	public void SetFOV(float value)
	{
		for (int i = 0; i < this.m_Cameras.Length; i++)
		{
			this.m_Cameras[i].fieldOfView = value;
		}
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x00052D28 File Offset: 0x00050F28
	public void DOFov(float value, float duration)
	{
		this.m_Active = false;
		for (int i = 0; i < this.m_Cameras.Length; i++)
		{
			this.m_Cameras[i].DOFieldOfView(value, duration).SetEase(Ease.Linear);
		}
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x00052D65 File Offset: 0x00050F65
	public void SetActiveFOV(bool active)
	{
		this.m_Active = active;
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00052D6E File Offset: 0x00050F6E
	public float FOV
	{
		get
		{
			if (this.m_Cameras != null && this.m_Cameras.Length != 0)
			{
				return this.m_Cameras[0].fieldOfView;
			}
			return 0f;
		}
	}

	// Token: 0x06000DDF RID: 3551 RVA: 0x00052D94 File Offset: 0x00050F94
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000BEE RID: 3054
	[SerializeField]
	private bool m_Active = true;

	// Token: 0x04000BEF RID: 3055
	[SerializeField]
	private float m_BaseFOV = 64f;

	// Token: 0x04000BF0 RID: 3056
	[SerializeField]
	private float m_RunFOV = 68f;

	// Token: 0x04000BF1 RID: 3057
	[SerializeField]
	private float m_TransitionSpeed = 0.2f;

	// Token: 0x04000BF2 RID: 3058
	private Camera[] m_Cameras;
}
