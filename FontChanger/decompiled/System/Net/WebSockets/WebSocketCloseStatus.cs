using System;

namespace System.Net.WebSockets
{
	// Token: 0x02000839 RID: 2105
	public enum WebSocketCloseStatus
	{
		// Token: 0x0400289F RID: 10399
		NormalClosure = 1000,
		// Token: 0x040028A0 RID: 10400
		EndpointUnavailable,
		// Token: 0x040028A1 RID: 10401
		ProtocolError,
		// Token: 0x040028A2 RID: 10402
		InvalidMessageType,
		// Token: 0x040028A3 RID: 10403
		Empty = 1005,
		// Token: 0x040028A4 RID: 10404
		InvalidPayloadData = 1007,
		// Token: 0x040028A5 RID: 10405
		PolicyViolation,
		// Token: 0x040028A6 RID: 10406
		MessageTooBig,
		// Token: 0x040028A7 RID: 10407
		MandatoryExtension,
		// Token: 0x040028A8 RID: 10408
		InternalServerError
	}
}
