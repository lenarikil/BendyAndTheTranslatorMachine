using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000C8 RID: 200
public class CH4BendyVentAnimationEvents : TMGMonoBehaviour
{
	// Token: 0x06000984 RID: 2436 RVA: 0x0003DBAD File Offset: 0x0003BDAD
	public void OnComplete()
	{
		this.m_Controller.OnComplete();
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x0003DBBA File Offset: 0x0003BDBA
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000885 RID: 2181
	[SerializeField]
	private CH4BendyVent m_Controller;
}
