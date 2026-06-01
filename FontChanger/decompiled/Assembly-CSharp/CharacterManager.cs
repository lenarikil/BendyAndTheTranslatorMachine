using System;
using Ai;
using TMG.Core;

// Token: 0x020001AC RID: 428
public class CharacterManager : TMGAbstractDisposable
{
	// Token: 0x060012AF RID: 4783 RVA: 0x00067A6D File Offset: 0x00065C6D
	protected override void OnDisposed()
	{
		this.Bendy = null;
		this.Boris = null;
		this.Player = null;
		this.BruteBoris = null;
		base.OnDisposed();
	}

	// Token: 0x040011D2 RID: 4562
	public BendyAi Bendy;

	// Token: 0x040011D3 RID: 4563
	public BorisAi Boris;

	// Token: 0x040011D4 RID: 4564
	public PlayerController Player;

	// Token: 0x040011D5 RID: 4565
	public BruteBorisAi BruteBoris;
}
