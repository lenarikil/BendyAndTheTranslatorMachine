using System;
using UnityEngine;

// Token: 0x02000084 RID: 132
public class CH3LabyrinthController : BaseController
{
	// Token: 0x060005CC RID: 1484 RVA: 0x000258DB File Offset: 0x00023ADB
	public void Initialize()
	{
	}

	// Token: 0x04000561 RID: 1377
	[Header("Points")]
	[SerializeField]
	private Transform m_StartPoint;

	// Token: 0x04000562 RID: 1378
	[SerializeField]
	private Transform m_EndPoint;
}
