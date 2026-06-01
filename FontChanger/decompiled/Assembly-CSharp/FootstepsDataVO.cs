using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200017A RID: 378
public class FootstepsDataVO : TMGAbstractDisposable
{
	// Token: 0x06001129 RID: 4393 RVA: 0x000623F4 File Offset: 0x000605F4
	public static FootstepsDataVO Create(FootstepTypes type, AudioClip[] clips)
	{
		return new FootstepsDataVO
		{
			Type = type,
			Clips = clips
		};
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x00062409 File Offset: 0x00060609
	public static FootstepsDataVO Create(FootstepTypes type, string id)
	{
		return new FootstepsDataVO
		{
			Type = type,
			ID = id
		};
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x0006241E File Offset: 0x0006061E
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001081 RID: 4225
	public FootstepTypes Type;

	// Token: 0x04001082 RID: 4226
	public AudioClip[] Clips;

	// Token: 0x04001083 RID: 4227
	public string ID;
}
