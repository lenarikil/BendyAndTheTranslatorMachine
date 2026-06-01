using System;
using TMG.Core;

// Token: 0x020001FD RID: 509
public class NavInputDataVO : TMGAbstractDisposable
{
	// Token: 0x17000176 RID: 374
	// (get) Token: 0x060015CB RID: 5579 RVA: 0x00076A05 File Offset: 0x00074C05
	// (set) Token: 0x060015CC RID: 5580 RVA: 0x00076A0D File Offset: 0x00074C0D
	public string Input { get; private set; }

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x060015CD RID: 5581 RVA: 0x00076A16 File Offset: 0x00074C16
	// (set) Token: 0x060015CE RID: 5582 RVA: 0x00076A1E File Offset: 0x00074C1E
	public string Description { get; private set; }

	// Token: 0x060015D0 RID: 5584 RVA: 0x00076A2F File Offset: 0x00074C2F
	public static NavInputDataVO Create(string input, string description)
	{
		return new NavInputDataVO
		{
			Input = input,
			Description = description
		};
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x00076A44 File Offset: 0x00074C44
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}
}
