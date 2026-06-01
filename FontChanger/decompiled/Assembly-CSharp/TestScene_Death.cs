using System;
using TMG.Core;

// Token: 0x02000223 RID: 547
public class TestScene_Death : TMGMonoBehaviour
{
	// Token: 0x060016BB RID: 5819 RVA: 0x0007A181 File Offset: 0x00078381
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.DeathController.Activate();
	}

	// Token: 0x040014EE RID: 5358
	public DeathController DeathController;
}
