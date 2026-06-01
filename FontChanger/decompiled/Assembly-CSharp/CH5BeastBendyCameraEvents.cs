using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000FA RID: 250
public class CH5BeastBendyCameraEvents : TMGMonoBehaviour
{
	// Token: 0x06000BF1 RID: 3057 RVA: 0x0004C9B1 File Offset: 0x0004ABB1
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Controller = Object.FindObjectOfType<CH5ThroneRoom>();
	}

	// Token: 0x06000BF2 RID: 3058 RVA: 0x0004C9C4 File Offset: 0x0004ABC4
	public void OnComplete()
	{
		this.m_Controller.RevealOnComplete();
	}

	// Token: 0x04000ACA RID: 2762
	private CH5ThroneRoom m_Controller;
}
