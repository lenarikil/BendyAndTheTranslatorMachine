using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000DF RID: 223
public class CH5AliceOpeningAnimations : TMGMonoBehaviour
{
	// Token: 0x06000AA2 RID: 2722 RVA: 0x000431AD File Offset: 0x000413AD
	public void DisableBrush()
	{
		this.m_Controller.DisableBrush();
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x000431BA File Offset: 0x000413BA
	public void EnableBrush()
	{
		this.m_Controller.EnableBrush();
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x000431C7 File Offset: 0x000413C7
	public void EnableSeeingTool()
	{
		this.m_Controller.EnableSeeingTool();
	}

	// Token: 0x06000AA5 RID: 2725 RVA: 0x000431D4 File Offset: 0x000413D4
	public void DropSeeingTool()
	{
		this.m_Controller.DropSeeingTool();
	}

	// Token: 0x06000AA6 RID: 2726 RVA: 0x000431E1 File Offset: 0x000413E1
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400096C RID: 2412
	[SerializeField]
	private CH5OpeningScenes m_Controller;
}
