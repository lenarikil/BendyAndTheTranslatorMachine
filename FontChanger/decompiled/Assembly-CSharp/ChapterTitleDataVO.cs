using System;
using I2.Loc;
using TMG.Core;

// Token: 0x02000176 RID: 374
public class ChapterTitleDataVO : TMGAbstractDisposable
{
	// Token: 0x0600111B RID: 4379 RVA: 0x00062280 File Offset: 0x00060480
	public static ChapterTitleDataVO Create(string chapter, string title, bool showBlocker = true)
	{
		string text = chapter;
		if (LocalizationManager.TryGetTranslation(chapter, out text, true, 0, true, true, null, null))
		{
			chapter = text;
		}
		text = title;
		if (LocalizationManager.TryGetTranslation(title, out text, true, 0, true, true, null, null))
		{
			title = text;
		}
		return new ChapterTitleDataVO
		{
			Chapter = chapter,
			Title = title,
			ShowBlocker = showBlocker
		};
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x000622D1 File Offset: 0x000604D1
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001077 RID: 4215
	public string Chapter;

	// Token: 0x04001078 RID: 4216
	public string Title;

	// Token: 0x04001079 RID: 4217
	public bool ShowBlocker;
}
