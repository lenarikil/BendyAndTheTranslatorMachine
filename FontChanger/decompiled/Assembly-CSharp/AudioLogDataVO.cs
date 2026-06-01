using System;
using I2.Loc;
using TMG.Core;
using UnityEngine;

// Token: 0x02000175 RID: 373
public class AudioLogDataVO : TMGAbstractDisposable
{
	// Token: 0x06001119 RID: 4377 RVA: 0x00062259 File Offset: 0x00060459
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001072 RID: 4210
	public LocalizedString Name;

	// Token: 0x04001073 RID: 4211
	public LocalizedString Log;

	// Token: 0x04001074 RID: 4212
	public string NameString = string.Empty;

	// Token: 0x04001075 RID: 4213
	public string LogString = string.Empty;

	// Token: 0x04001076 RID: 4214
	public Vector3 LogWorldPosition;
}
