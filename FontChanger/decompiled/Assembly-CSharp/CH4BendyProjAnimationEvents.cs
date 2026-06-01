using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000C6 RID: 198
public class CH4BendyProjAnimationEvents : TMGMonoBehaviour
{
	// Token: 0x0600097A RID: 2426 RVA: 0x0003D96E File Offset: 0x0003BB6E
	public void EventOnComplete()
	{
		this.m_Controller.EventOnComplete();
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x0003D97B File Offset: 0x0003BB7B
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400087C RID: 2172
	[SerializeField]
	private CH4ProjectionistBendyFight m_Controller;
}
