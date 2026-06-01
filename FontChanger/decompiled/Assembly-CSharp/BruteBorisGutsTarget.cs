using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000F8 RID: 248
public class BruteBorisGutsTarget : TMGMonoBehaviour, IHittable
{
	// Token: 0x06000BE8 RID: 3048 RVA: 0x0004C71E File Offset: 0x0004A91E
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		if (weaponInfo == null)
		{
			return;
		}
		if (this.m_Boris)
		{
			this.m_Boris.Hit(weaponInfo.IsBullet);
		}
	}

	// Token: 0x04000AC0 RID: 2752
	[SerializeField]
	private BruteBorisAi m_Boris;
}
