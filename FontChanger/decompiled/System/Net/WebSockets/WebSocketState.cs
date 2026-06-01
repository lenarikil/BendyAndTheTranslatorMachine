using System;

namespace System.Net.WebSockets
{
	// Token: 0x0200083F RID: 2111
	public enum WebSocketState
	{
		// Token: 0x040028BF RID: 10431
		None,
		// Token: 0x040028C0 RID: 10432
		Connecting,
		// Token: 0x040028C1 RID: 10433
		Open,
		// Token: 0x040028C2 RID: 10434
		CloseSent,
		// Token: 0x040028C3 RID: 10435
		CloseReceived,
		// Token: 0x040028C4 RID: 10436
		Closed,
		// Token: 0x040028C5 RID: 10437
		Aborted
	}
}
