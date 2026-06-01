using System;
using System.Collections;
using TMG.Core;
using UnityEngine;

// Token: 0x02000127 RID: 295
[Serializable]
public class FirstPersonHeadBob : TMGAbstractDisposable
{
	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x000530EC File Offset: 0x000512EC
	public bool isActive
	{
		get
		{
			return this.m_Active;
		}
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x000530F4 File Offset: 0x000512F4
	// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x000530FC File Offset: 0x000512FC
	public float JumpOffset { get; private set; }

	// Token: 0x06000DE8 RID: 3560 RVA: 0x00053108 File Offset: 0x00051308
	public void Init(Transform cameraContainer, float stepInterval)
	{
		if (!this.m_Active)
		{
			return;
		}
		this.m_CameraContainer = cameraContainer;
		this.m_StepInterval = stepInterval;
		this.m_OriginalCameraPosition = this.m_CameraContainer.localPosition;
		this.m_IsCrawling = false;
		this.m_Time = this.m_Bobcurve[this.m_Bobcurve.length - 1].time;
	}

	// Token: 0x06000DE9 RID: 3561 RVA: 0x0005316C File Offset: 0x0005136C
	public void UpdateCameraPosition(float magnitude, float speed)
	{
		if (!this.m_Active || !GameManager.Instance.PlayerSettings.ViewBobbing)
		{
			this.m_CameraContainer.localPosition = this.m_OriginalCameraPosition;
			return;
		}
		Vector3 vector;
		if (magnitude > 0.05f)
		{
			this.m_CameraContainer.localPosition = this.DoHeadBob(magnitude + speed);
			vector = this.m_CameraContainer.localPosition;
			vector.y = this.m_CameraContainer.localPosition.y - this.JumpOffset;
			this.m_CurrentCameraPosition = vector;
		}
		else
		{
			vector = Vector3.Lerp(this.m_CameraContainer.localPosition, this.m_OriginalCameraPosition, 0.2f);
			vector.y -= this.JumpOffset;
		}
		this.m_CameraContainer.localPosition = vector;
	}

	// Token: 0x06000DEA RID: 3562 RVA: 0x00053230 File Offset: 0x00051430
	private Vector3 DoHeadBob(float speed)
	{
		if (!this.m_Active)
		{
			return Vector3.zero;
		}
		float num = this.m_OriginalCameraPosition.x + this.m_Bobcurve.Evaluate(this.m_CyclePositionX) * this.m_HorizontalBobRange;
		float num2 = this.m_OriginalCameraPosition.y + this.m_Bobcurve.Evaluate(this.m_CyclePositionY) * this.m_VerticalBobRange;
		if (this.m_IsCrawling)
		{
			num = (this.m_OriginalCameraPosition.z + this.m_Bobcurve.Evaluate(this.m_CyclePositionX) * this.m_HorizontalBobRange) * 3f;
			num2 = this.m_OriginalCameraPosition.y + this.m_Bobcurve.Evaluate(this.m_CyclePositionY) * this.m_VerticalBobRange / 2f;
		}
		this.m_CyclePositionX += speed * Time.deltaTime / this.m_StepInterval;
		this.m_CyclePositionY += speed * Time.deltaTime / this.m_StepInterval * this.m_VerticaltoHorizontalRatio;
		if (this.m_CyclePositionX > this.m_Time)
		{
			this.m_CyclePositionX -= this.m_Time;
		}
		if (this.m_CyclePositionY > this.m_Time)
		{
			this.m_CyclePositionY -= this.m_Time;
		}
		if (!this.m_IsCrawling)
		{
			return new Vector3(num, num2, 0f);
		}
		return new Vector3(num / 2f, num2, num);
	}

	// Token: 0x06000DEB RID: 3563 RVA: 0x00053398 File Offset: 0x00051598
	private Vector3 DoHeadReset()
	{
		if (!this.m_Active)
		{
			return Vector3.zero;
		}
		float num = Time.deltaTime * 1f;
		Vector3 originalCameraPosition = this.m_OriginalCameraPosition;
		originalCameraPosition.x -= this.JumpOffset;
		originalCameraPosition.y -= this.JumpOffset;
		float num2 = num / Vector3.Distance(this.m_CurrentCameraPosition, originalCameraPosition);
		return Vector3.Lerp(this.m_CurrentCameraPosition, originalCameraPosition, num2);
	}

	// Token: 0x06000DEC RID: 3564 RVA: 0x00053402 File Offset: 0x00051602
	public IEnumerator DoJumpBob()
	{
		if (!this.m_EnableJumpBob || !GameManager.Instance.PlayerSettings.ViewBobbing)
		{
			yield break;
		}
		float time = 0f;
		while (time < this.m_JumpBobDuration)
		{
			this.JumpOffset = Mathf.Lerp(0f, this.m_JumpBobAmount, time / this.m_JumpBobDuration);
			time += Time.deltaTime;
			yield return new WaitForFixedUpdate();
		}
		time = 0f;
		while (time < this.m_JumpBobDuration)
		{
			this.JumpOffset = Mathf.Lerp(this.m_JumpBobAmount, 0f, time / this.m_JumpBobDuration);
			time += Time.deltaTime;
			yield return new WaitForFixedUpdate();
		}
		this.JumpOffset = 0f;
		yield break;
	}

	// Token: 0x06000DED RID: 3565 RVA: 0x00053411 File Offset: 0x00051611
	public void SetActive(bool active)
	{
		this.m_Active = active;
		this.m_EnableJumpBob = active;
	}

	// Token: 0x06000DEE RID: 3566 RVA: 0x00053421 File Offset: 0x00051621
	public void CrawlSetActive(bool active)
	{
		this.m_IsCrawling = active;
	}

	// Token: 0x06000DEF RID: 3567 RVA: 0x0005342A File Offset: 0x0005162A
	protected override void OnDisposed()
	{
		this.m_CameraContainer = null;
		base.OnDisposed();
	}

	// Token: 0x04000BFF RID: 3071
	[SerializeField]
	private bool m_Active = true;

	// Token: 0x04000C00 RID: 3072
	[SerializeField]
	private float m_HorizontalBobRange = 0.15f;

	// Token: 0x04000C01 RID: 3073
	[SerializeField]
	private float m_VerticalBobRange = 0.15f;

	// Token: 0x04000C02 RID: 3074
	[SerializeField]
	private AnimationCurve m_Bobcurve;

	// Token: 0x04000C03 RID: 3075
	[SerializeField]
	private float m_VerticaltoHorizontalRatio = 2f;

	// Token: 0x04000C04 RID: 3076
	[Header("Jump Bob")]
	[SerializeField]
	private bool m_EnableJumpBob = true;

	// Token: 0x04000C05 RID: 3077
	[SerializeField]
	private float m_JumpBobDuration = 0.2f;

	// Token: 0x04000C06 RID: 3078
	[SerializeField]
	private float m_JumpBobAmount = 0.1f;

	// Token: 0x04000C08 RID: 3080
	private Transform m_CameraContainer;

	// Token: 0x04000C09 RID: 3081
	private Vector3 m_OriginalCameraPosition;

	// Token: 0x04000C0A RID: 3082
	private Vector3 m_CurrentCameraPosition;

	// Token: 0x04000C0B RID: 3083
	private float m_CyclePositionX;

	// Token: 0x04000C0C RID: 3084
	private float m_CyclePositionY;

	// Token: 0x04000C0D RID: 3085
	private float m_StepInterval;

	// Token: 0x04000C0E RID: 3086
	private float m_Time;

	// Token: 0x04000C0F RID: 3087
	private bool m_IsCrawling;
}
