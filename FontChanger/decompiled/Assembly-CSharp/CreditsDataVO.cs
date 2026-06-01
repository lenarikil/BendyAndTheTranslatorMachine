using System;
using TMG.Core;

// Token: 0x02000178 RID: 376
public class CreditsDataVO : TMGAbstractDisposable
{
	// Token: 0x06001123 RID: 4387 RVA: 0x00062335 File Offset: 0x00060535
	public CreditsDataVO(bool isChapterTwo)
	{
		this.IsChapterTwo = isChapterTwo;
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x00062344 File Offset: 0x00060544
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400107D RID: 4221
	public bool IsChapterTwo;
}
