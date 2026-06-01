using System;
using I2.Loc;
using TMG.Core;
using UnityEngine;

// Token: 0x02000179 RID: 377
public class DialogueDataVO : TMGAbstractDisposable
{
	// Token: 0x06001126 RID: 4390 RVA: 0x00062354 File Offset: 0x00060554
	public static DialogueDataVO Create(string dialogue, string subtitles, bool isTrimmed = false)
	{
		string text = subtitles;
		if (LocalizationManager.TryGetTranslation(subtitles, out text, true, 0, true, true, null, null))
		{
			subtitles = text;
		}
		SubtitleDataVO subtitleDataVO = SubtitleDataVO.Create(subtitles, 0f, isTrimmed);
		return new DialogueDataVO
		{
			Dialogue = dialogue,
			Subtitles = subtitleDataVO
		};
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x00062398 File Offset: 0x00060598
	public static DialogueDataVO Create(AudioClip dialogue, string subtitles, bool isTrimmed = false)
	{
		string text = subtitles;
		if (LocalizationManager.TryGetTranslation(subtitles, out text, true, 0, true, true, null, null))
		{
			subtitles = text;
		}
		SubtitleDataVO subtitleDataVO = SubtitleDataVO.Create(subtitles, 0f, isTrimmed);
		return new DialogueDataVO
		{
			DialogueClip = dialogue,
			Subtitles = subtitleDataVO
		};
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x000623DA File Offset: 0x000605DA
	protected override void OnDisposed()
	{
		this.Subtitles.Dispose();
		this.Subtitles = null;
		base.OnDisposed();
	}

	// Token: 0x0400107E RID: 4222
	public string Dialogue;

	// Token: 0x0400107F RID: 4223
	public AudioClip DialogueClip;

	// Token: 0x04001080 RID: 4224
	public SubtitleDataVO Subtitles;
}
