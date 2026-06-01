using System;
using UnityEngine;

// Token: 0x02000218 RID: 536
public class ThrowableCart : ThrowableObject
{
	// Token: 0x0600166B RID: 5739 RVA: 0x00078CCC File Offset: 0x00076ECC
	public override void DoHitStuff(Vector3 hitPosition)
	{
		base.DoHitStuff(hitPosition);
		this.m_Boris.AttackTarget(base.transform.position, 8f, false);
	}

	// Token: 0x040014B2 RID: 5298
	[SerializeField]
	private BruteBorisAi m_Boris;
}
