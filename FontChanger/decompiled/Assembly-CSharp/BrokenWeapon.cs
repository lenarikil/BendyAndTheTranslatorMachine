using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x02000214 RID: 532
public class BrokenWeapon : TMGMonoBehaviour
{
	// Token: 0x06001657 RID: 5719 RVA: 0x000786C4 File Offset: 0x000768C4
	public void Break(Transform weapon, Vector3 fromPosition)
	{
		base.transform.position = weapon.position;
		base.transform.rotation = weapon.rotation;
		for (int i = 0; i < this.m_Pieces.Count; i++)
		{
			this.m_Pieces[i].transform.SetParent(null);
			this.m_Pieces[i].AddExplosionForce(5f, fromPosition, 15f, 1f, ForceMode.Impulse);
		}
		base.Dispose();
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x00078748 File Offset: 0x00076948
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400149D RID: 5277
	[SerializeField]
	private List<Rigidbody> m_Pieces;
}
