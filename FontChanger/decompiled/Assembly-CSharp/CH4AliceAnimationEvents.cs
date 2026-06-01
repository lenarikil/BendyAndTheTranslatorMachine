using System;
using UnityEngine;

// Token: 0x020000C5 RID: 197
public class CH4AliceAnimationEvents : MonoBehaviour
{
	// Token: 0x06000976 RID: 2422 RVA: 0x0003D93F File Offset: 0x0003BB3F
	public void AliceHit()
	{
		this.m_Controller.AliceHit();
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x0003D94C File Offset: 0x0003BB4C
	public void AliceFall()
	{
		this.m_Controller.AliceFall();
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x0003D959 File Offset: 0x0003BB59
	public void LookAtAlice()
	{
		this.m_Controller.LookAtAlice();
	}

	// Token: 0x0400087B RID: 2171
	[SerializeField]
	private CH4ClosingSequenceController m_Controller;
}
