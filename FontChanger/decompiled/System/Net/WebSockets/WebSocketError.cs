using System;

namespace System.Net.WebSockets
{
	// Token: 0x0200083B RID: 2107
	public enum WebSocketError
	{
		// Token: 0x040028AA RID: 10410
		Success,
		// Token: 0x040028AB RID: 10411
		InvalidMessageType,
		// Token: 0x040028AC RID: 10412
		Faulted,
		// Token: 0x040028AD RID: 10413
		NativeError,
		// Token: 0x040028AE RID: 10414
		NotAWebSocket,
		// Token: 0x040028AF RID: 10415
		UnsupportedVersion,
		// Token: 0x040028B0 RID: 10416
		UnsupportedProtocol,
		// Token: 0x040028B1 RID: 10417
		HeaderError,
		// Token: 0x040028B2 RID: 10418
		ConnectionClosedPrematurely,
		// Token: 0x040028B3 RID: 10419
		InvalidState
	}
}
