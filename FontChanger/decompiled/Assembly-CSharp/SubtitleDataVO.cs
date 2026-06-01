using System;
using TMG.Core;

// Token: 0x0200017F RID: 383
public class SubtitleDataVO : TMGAbstractDisposable
{
	// Token: 0x06001140 RID: 4416 RVA: 0x00062580 File Offset: 0x00060780
	public static SubtitleDataVO Create(string subtitles, float duration, bool isTrimmed = false)
	{
		return new SubtitleDataVO
		{
			Subtitles = subtitles,
			Duration = duration,
			IsTrimmed = isTrimmed
		};
	}

	// Token: 0x04001093 RID: 4243
	public string Subtitles;

	// Token: 0x04001094 RID: 4244
	public float Duration;

	// Token: 0x04001095 RID: 4245
	public bool IsTrimmed;
}
