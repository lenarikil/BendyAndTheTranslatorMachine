using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000D4 RID: 212
public class CH4LostOneCrazyAnimations : TMGMonoBehaviour
{
	// Token: 0x06000A43 RID: 2627 RVA: 0x0004129B File Offset: 0x0003F49B
	public void Footstep()
	{
		this.m_Controller.PlayFootsteps();
	}

	// Token: 0x06000A44 RID: 2628 RVA: 0x000412A8 File Offset: 0x0003F4A8
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000912 RID: 2322
	[SerializeField]
	private CH4LostOneCrazy m_Controller;
}
