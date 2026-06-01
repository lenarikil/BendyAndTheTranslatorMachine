using System;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

// Token: 0x0200020E RID: 526
public class FreeRoamCamera : TMGMonoBehaviour
{
	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06001627 RID: 5671 RVA: 0x00077C1C File Offset: 0x00075E1C
	private Transform m_FreeRoamCam
	{
		get
		{
			if (!this.m_Cam && GameManager.Instance.GameCamera)
			{
				this.m_Cam = GameManager.Instance.GameCamera.CameraContainer;
				this.m_CamParent = this.m_Cam.parent;
			}
			return this.m_Cam;
		}
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x00077C74 File Offset: 0x00075E74
	private void Update()
	{
		if (GameManager.Instance.isPaused)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.T))
		{
			this.m_IsActive = !this.m_IsActive;
			if (this.m_IsActive)
			{
				this.m_FreeRoamCam.transform.SetParent(null);
				this.m_FreeRoamCam.eulerAngles = this.m_FreeRoamCam.eulerAngles;
				GameManager.Instance.Player.gameObject.SetActive(false);
				GameManager.Instance.HideCrosshair();
				this.m_TSpeed = 0.8f;
			}
			else
			{
				GameManager.Instance.Player.gameObject.SetActive(true);
				GameManager.Instance.Player.GoToAndLookAt(this.m_FreeRoamCam);
				this.m_FreeRoamCam.SetParent(this.m_CamParent);
				this.m_FreeRoamCam.localPosition = Vector3.zero;
				this.m_FreeRoamCam.localEulerAngles = Vector3.zero;
				GameManager.Instance.ShowCrosshair();
				this.m_TSpeed = 0f;
			}
		}
		if (this.m_IsActive)
		{
			float num = (float)(PlayerInput.Run() ? 4 : 1);
			this.m_FreeRoamCam.position += this.m_FreeRoamCam.right * (PlayerInput.MoveX() * num) + this.m_FreeRoamCam.forward * (PlayerInput.MoveY() * num);
			this.m_FreeRoamCam.eulerAngles += new Vector3(-(PlayerInput.LookY(this.m_TSpeed) * 2f), PlayerInput.LookX(this.m_TSpeed) * 2f, 0f);
		}
	}

	// Token: 0x04001480 RID: 5248
	private Transform m_CamParent;

	// Token: 0x04001481 RID: 5249
	private Transform m_Cam;

	// Token: 0x04001482 RID: 5250
	private bool m_IsActive;

	// Token: 0x04001483 RID: 5251
	private Quaternion m_TargetRotation;

	// Token: 0x04001484 RID: 5252
	private float m_TSpeed;
}
