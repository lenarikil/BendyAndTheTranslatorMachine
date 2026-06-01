using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000FC RID: 252
public class CH5BendyDeathEvents : TMGMonoBehaviour
{
	// Token: 0x06000BF7 RID: 3063 RVA: 0x0004CA43 File Offset: 0x0004AC43
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Controller = Object.FindObjectOfType<CH5TheEnd>();
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x0004CA56 File Offset: 0x0004AC56
	public void BlankScreen1()
	{
		this.m_Controller.BlankScreen1();
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x0004CA63 File Offset: 0x0004AC63
	public void BlankScreen2()
	{
		this.m_Controller.BlankScreen2();
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x0004CA70 File Offset: 0x0004AC70
	public void TheEnd1()
	{
		this.m_Controller.TheEnd1();
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x0004CA7D File Offset: 0x0004AC7D
	public void TheEnd2()
	{
		this.m_Controller.TheEnd2();
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x0004CA8A File Offset: 0x0004AC8A
	public void TheEndRest()
	{
		this.m_Controller.TheEndRest();
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x0004CA97 File Offset: 0x0004AC97
	public void THE_END()
	{
		this.m_Controller.THE_END();
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x0004CAA4 File Offset: 0x0004ACA4
	protected override void OnDisposed()
	{
		this.m_Controller = null;
		base.OnDisposed();
	}

	// Token: 0x04000ACF RID: 2767
	private CH5TheEnd m_Controller;
}
