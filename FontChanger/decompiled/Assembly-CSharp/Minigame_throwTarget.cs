using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001BA RID: 442
public class Minigame_throwTarget : TMGMonoBehaviour, IHittable
{
	// Token: 0x06001376 RID: 4982 RVA: 0x0006B6E5 File Offset: 0x000698E5
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		if (weaponInfo == null)
		{
			return;
		}
		if (this.m_MiniGame != null)
		{
			this.m_MiniGame.AddScore(this.m_Score);
		}
	}

	// Token: 0x04001262 RID: 4706
	[SerializeField]
	private WinnableMiniGameBaseController m_MiniGame;

	// Token: 0x04001263 RID: 4707
	[SerializeField]
	private int m_Score;
}
