using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000177 RID: 375
public class CollectableDataVO : TMGAbstractDisposable
{
	// Token: 0x0600111E RID: 4382 RVA: 0x000622E1 File Offset: 0x000604E1
	public static CollectableDataVO Create(string audioClip, string lookup, string sprite)
	{
		return new CollectableDataVO(audioClip, lookup, sprite);
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x000622EB File Offset: 0x000604EB
	public static CollectableDataVO Create(AudioClip audioClip, string lookup, string sprite)
	{
		return new CollectableDataVO(audioClip, lookup, sprite);
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x000622F5 File Offset: 0x000604F5
	public CollectableDataVO(string audioClip, string lookup, string sprite)
	{
		this.AudioClipString = audioClip;
		this.SpriteLookup = SpriteLookupDataVO.Create(lookup, sprite);
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x00062311 File Offset: 0x00060511
	public CollectableDataVO(AudioClip audioClip, string lookup, string sprite)
	{
		this.AudioClip = audioClip;
		this.SpriteLookup = SpriteLookupDataVO.Create(lookup, sprite);
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x0006232D File Offset: 0x0006052D
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400107A RID: 4218
	public AudioClip AudioClip;

	// Token: 0x0400107B RID: 4219
	public string AudioClipString;

	// Token: 0x0400107C RID: 4220
	public SpriteLookupDataVO SpriteLookup;
}
