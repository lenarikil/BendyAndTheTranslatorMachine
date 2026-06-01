using System;
using UnityEngine;

// Token: 0x020001A5 RID: 421
public interface IHittable
{
	// Token: 0x06001255 RID: 4693
	void Hit(RaycastHit hit, WeaponInfo weaponInfo = null);
}
