using System;

// Token: 0x020001B9 RID: 441
public class Minigame_Template : WinnableMiniGameBaseController
{
	// Token: 0x06001371 RID: 4977 RVA: 0x0006B6AE File Offset: 0x000698AE
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x0006B6B6 File Offset: 0x000698B6
	public override void HandleGameStartupSequence()
	{
		base.HandleGameStartupSequence();
		base.HandleOnPrepHeldObject();
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x0006B6C4 File Offset: 0x000698C4
	public override void BeginGameLoops()
	{
		base.BeginGameLoops();
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x0006B6CC File Offset: 0x000698CC
	public override void Update()
	{
		base.Update();
		WinnableMiniGameBaseController.MiniGameState currentState = base.CurrentState;
	}
}
