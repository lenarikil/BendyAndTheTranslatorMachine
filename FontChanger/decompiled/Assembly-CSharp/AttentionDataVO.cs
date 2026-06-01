using System;
using TMG.Core;

// Token: 0x020001FC RID: 508
public class AttentionDataVO : TMGAbstractDisposable
{
	// Token: 0x060015C9 RID: 5577 RVA: 0x000769E7 File Offset: 0x00074BE7
	public AttentionDataVO(string header, string message)
	{
		this.Header = header;
		this.Message = message;
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x000769FD File Offset: 0x00074BFD
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001436 RID: 5174
	public string Header;

	// Token: 0x04001437 RID: 5175
	public string Message;
}
