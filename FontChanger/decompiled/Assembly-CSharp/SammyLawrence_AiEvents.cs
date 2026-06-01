using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000139 RID: 313
public class SammyLawrence_AiEvents : TMGMonoBehaviour
{
	// Token: 0x06000F6B RID: 3947 RVA: 0x0005AAE6 File Offset: 0x00058CE6
	public void Attack()
	{
		this.m_sammy.AttackTarget();
		this.m_sammy.BreakPlank();
	}

	// Token: 0x06000F6C RID: 3948 RVA: 0x0005AAFE File Offset: 0x00058CFE
	public void Attack_NoDamage()
	{
		this.m_sammy.BreakPlank();
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x0005AB0B File Offset: 0x00058D0B
	public void GetAxe()
	{
		this.m_sammy.GetAxe();
	}

	// Token: 0x04000D1B RID: 3355
	[SerializeField]
	private SammyLawrence_Ai m_sammy;
}
