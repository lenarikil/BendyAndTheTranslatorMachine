using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021C RID: 540
[Serializable]
public class WeaponInfo
{
	// Token: 0x040014D0 RID: 5328
	public int Damage;

	// Token: 0x040014D1 RID: 5329
	public ImpactType ImpactType;

	// Token: 0x040014D2 RID: 5330
	public List<AudioClip> Audio;

	// Token: 0x040014D3 RID: 5331
	public GameObject Attacker;

	// Token: 0x040014D4 RID: 5332
	public bool IsBullet;
}
