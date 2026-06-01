using System;
using I2.Loc;
using TMG.Core;

// Token: 0x020001FE RID: 510
public class TutorialDataVO : TMGAbstractDisposable
{
	// Token: 0x060015D2 RID: 5586 RVA: 0x00076A4C File Offset: 0x00074C4C
	public TutorialDataVO(string actionLbl)
	{
		this.ActionRaw = actionLbl;
		string empty = string.Empty;
		if (LocalizationManager.TryGetTranslation(actionLbl, out empty, true, 0, true, true, null, null))
		{
			actionLbl = empty;
		}
		this.Action = actionLbl;
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x00076A86 File Offset: 0x00074C86
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400143A RID: 5178
	public string Action;

	// Token: 0x0400143B RID: 5179
	public string ActionRaw;
}
