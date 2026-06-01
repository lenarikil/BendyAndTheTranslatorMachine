using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000126 RID: 294
[Serializable]
public class CameraMovements : TMGAbstractDisposable
{
	// Token: 0x06000DE1 RID: 3553 RVA: 0x00052DCC File Offset: 0x00050FCC
	public void Init(Transform parent, Transform cameraContainer)
	{
		if (!this.m_Active)
		{
			return;
		}
		this.m_ActualCamera = cameraContainer;
		this.m_OriginalRotation = this.m_ActualCamera.localRotation;
		this.m_Target = new GameObject("Forward Camera Target").transform;
		this.m_Target.SetParent(parent);
		this.m_Target.localPosition = Vector3.forward;
		this.m_Target.localEulerAngles = Vector3.zero;
	}

	// Token: 0x06000DE2 RID: 3554 RVA: 0x00052E3C File Offset: 0x0005103C
	public void Sway(Transform cameraContainer)
	{
		this.m_ActualCamera.localRotation = this.m_OriginalRotation;
		if (!this.m_Active || !GameManager.Instance.PlayerSettings.ViewSwaying)
		{
			return;
		}
		Vector3 vector = cameraContainer.InverseTransformPoint(this.m_Target.position);
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		num = Mathf.Clamp(num, -10.5f, 10.5f);
		this.m_ActualCamera.localRotation = this.m_OriginalRotation * Quaternion.Euler(0f, num, 0f);
		vector = cameraContainer.InverseTransformPoint(this.m_Target.position);
		float num2 = Mathf.Atan2(vector.y, vector.z) * 57.29578f;
		num2 = Mathf.Clamp(num2, -10.5f, 10.5f);
		Vector3 vector2 = new Vector3(this.m_FollowAngles.x + Mathf.DeltaAngle(this.m_FollowAngles.x, num2), this.m_FollowAngles.y + Mathf.DeltaAngle(this.m_FollowAngles.y, num));
		this.m_FollowAngles = Vector3.SmoothDamp(this.m_FollowAngles, vector2, ref this.m_FollowVelocity, this.m_FollowSpeed);
		this.m_ActualCamera.localRotation = this.m_OriginalRotation * Quaternion.Euler(-this.m_FollowAngles.x, this.m_FollowAngles.y, 0f);
		float num3 = Mathf.PerlinNoise(0f, Time.time * this.m_SwaySpeed) - 0.5f;
		float num4 = Mathf.PerlinNoise(0f, Time.time * this.m_SwaySpeed + 100f) - 0.5f;
		num3 *= this.m_BaseSwayAmount;
		float num5 = num4 * this.m_BaseSwayAmount;
		float num6 = Mathf.PerlinNoise(0f, Time.time * this.m_SwaySpeed) - 0.5f + this.m_TrackingBias;
		float num7 = Mathf.PerlinNoise(0f, Time.time * this.m_SwaySpeed + 100f) - 0.5f + this.m_TrackingBias;
		num6 *= -this.m_TrackingSwayAmount * this.m_FollowVelocity.x;
		num7 *= this.m_TrackingSwayAmount * this.m_FollowVelocity.y;
		float num8 = num3 + num6;
		float num9 = num5 + num7;
		this.m_ActualCamera.Rotate(num8, num9, -num9 * 0.5f);
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x0005309B File Offset: 0x0005129B
	protected override void OnDisposed()
	{
		this.m_ActualCamera = null;
		this.m_Target = null;
		base.OnDisposed();
	}

	// Token: 0x04000BF3 RID: 3059
	[SerializeField]
	private bool m_Active = true;

	// Token: 0x04000BF4 RID: 3060
	[SerializeField]
	private float m_SwaySpeed = 0.6f;

	// Token: 0x04000BF5 RID: 3061
	[SerializeField]
	private float m_BaseSwayAmount = 1.5f;

	// Token: 0x04000BF6 RID: 3062
	[SerializeField]
	private float m_TrackingSwayAmount = 1.5f;

	// Token: 0x04000BF7 RID: 3063
	[SerializeField]
	private float m_TrackingBias;

	// Token: 0x04000BF8 RID: 3064
	[SerializeField]
	private float m_FollowSpeed = 1f;

	// Token: 0x04000BF9 RID: 3065
	private Transform m_ActualCamera;

	// Token: 0x04000BFA RID: 3066
	private Transform m_Target;

	// Token: 0x04000BFB RID: 3067
	private Quaternion m_OriginalRotation;

	// Token: 0x04000BFC RID: 3068
	private Vector3 m_FollowVelocity;

	// Token: 0x04000BFD RID: 3069
	private Vector3 m_FollowAngles;

	// Token: 0x04000BFE RID: 3070
	private Vector2 m_RotationRange;
}
