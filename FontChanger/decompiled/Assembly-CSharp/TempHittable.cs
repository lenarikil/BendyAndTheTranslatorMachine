using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200013D RID: 317
public class TempHittable : TMGMonoBehaviour, IHittable
{
	// Token: 0x14000071 RID: 113
	// (add) Token: 0x06000F89 RID: 3977 RVA: 0x0005B128 File Offset: 0x00059328
	// (remove) Token: 0x06000F8A RID: 3978 RVA: 0x0005B160 File Offset: 0x00059360
	public event EventHandler OnHit;

	// Token: 0x06000F8B RID: 3979 RVA: 0x0005B195 File Offset: 0x00059395
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo)
	{
		this.OnHit.Send(this);
		base.Dispose();
	}
}
