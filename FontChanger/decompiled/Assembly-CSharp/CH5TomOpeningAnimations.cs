using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020000F3 RID: 243
public class CH5TomOpeningAnimations : TMGMonoBehaviour
{
	// Token: 0x06000BA3 RID: 2979 RVA: 0x0004A2B6 File Offset: 0x000484B6
	public void TossSoupBowl()
	{
		this.m_Controller.TossSoupBowl();
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x0004A2C3 File Offset: 0x000484C3
	public void OpenDoor()
	{
		this.m_Controller.OpenDoor();
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x0004A2D0 File Offset: 0x000484D0
	public void CloseDoor()
	{
		this.m_Controller.CloseDoor();
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x0004A2DD File Offset: 0x000484DD
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000A75 RID: 2677
	[SerializeField]
	private CH5OpeningScenes m_Controller;
}
