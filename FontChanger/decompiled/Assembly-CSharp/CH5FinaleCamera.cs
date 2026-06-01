using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000E9 RID: 233
public class CH5FinaleCamera : TMGMonoBehaviour
{
	// Token: 0x06000AF8 RID: 2808 RVA: 0x00044CEB File Offset: 0x00042EEB
	public void Initialize()
	{
		this.m_CameraMovement.Init(this.m_HeadContainer, this.m_CameraContainer);
		GameManager.Instance.Player.SetCameraSway(false);
		this.m_IsInitialized = true;
	}

	// Token: 0x06000AF9 RID: 2809 RVA: 0x00044D1B File Offset: 0x00042F1B
	private void FixedUpdate()
	{
		if (!this.m_IsInitialized)
		{
			return;
		}
		this.m_CameraMovement.Sway(this.m_HeadContainer);
	}

	// Token: 0x040009B2 RID: 2482
	[SerializeField]
	private Transform m_HeadContainer;

	// Token: 0x040009B3 RID: 2483
	[SerializeField]
	private Transform m_CameraContainer;

	// Token: 0x040009B4 RID: 2484
	[SerializeField]
	private CameraMovements m_CameraMovement;

	// Token: 0x040009B5 RID: 2485
	private bool m_IsInitialized;
}
