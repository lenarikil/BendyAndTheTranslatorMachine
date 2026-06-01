using System;
using TMG.Core;

// Token: 0x0200017B RID: 379
public class GenericLoaderDataVO : TMGAbstractDisposable
{
	// Token: 0x0600112D RID: 4397 RVA: 0x0006242E File Offset: 0x0006062E
	public GenericLoaderDataVO(string sceneName)
	{
		this.SceneName = sceneName;
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x0006243D File Offset: 0x0006063D
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001084 RID: 4228
	public string SceneName;
}
