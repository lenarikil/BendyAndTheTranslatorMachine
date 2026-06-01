using System;
using TMG.Core;

// Token: 0x0200017C RID: 380
public class MenuItemButtonDataVO : TMGAbstractDisposable
{
	// Token: 0x17000149 RID: 329
	// (get) Token: 0x0600112F RID: 4399 RVA: 0x00062445 File Offset: 0x00060645
	// (set) Token: 0x06001130 RID: 4400 RVA: 0x0006244D File Offset: 0x0006064D
	public string Label { get; private set; }

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06001131 RID: 4401 RVA: 0x00062456 File Offset: 0x00060656
	// (set) Token: 0x06001132 RID: 4402 RVA: 0x0006245E File Offset: 0x0006065E
	public Action Callback { get; private set; }

	// Token: 0x06001134 RID: 4404 RVA: 0x0006246F File Offset: 0x0006066F
	public static MenuItemButtonDataVO Create(string label, Action callback)
	{
		return new MenuItemButtonDataVO
		{
			Label = label,
			Callback = callback
		};
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x00062484 File Offset: 0x00060684
	public void UpdateLabel(string label)
	{
		this.Label = label;
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x0006248D File Offset: 0x0006068D
	public void UpdateCallback(Action callback)
	{
		this.Callback = callback;
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x00062496 File Offset: 0x00060696
	protected override void OnDisposed()
	{
		this.Callback = null;
		base.OnDisposed();
	}
}
