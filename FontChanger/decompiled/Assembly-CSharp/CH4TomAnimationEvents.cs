using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000DC RID: 220
public class CH4TomAnimationEvents : TMGMonoBehaviour
{
	// Token: 0x06000A71 RID: 2673 RVA: 0x00041DE0 File Offset: 0x0003FFE0
	public void TomTap()
	{
		this.m_Controller.TomTap();
	}

	// Token: 0x06000A72 RID: 2674 RVA: 0x00041DED File Offset: 0x0003FFED
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000939 RID: 2361
	[SerializeField]
	private CH4ClosingSequenceController m_Controller;
}
