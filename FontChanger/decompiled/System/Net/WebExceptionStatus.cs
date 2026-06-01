using System;

namespace System.Net
{
	// Token: 0x02000607 RID: 1543
	public enum WebExceptionStatus
	{
		// Token: 0x04001C49 RID: 7241
		Success,
		// Token: 0x04001C4A RID: 7242
		NameResolutionFailure,
		// Token: 0x04001C4B RID: 7243
		ConnectFailure,
		// Token: 0x04001C4C RID: 7244
		ReceiveFailure,
		// Token: 0x04001C4D RID: 7245
		SendFailure,
		// Token: 0x04001C4E RID: 7246
		PipelineFailure,
		// Token: 0x04001C4F RID: 7247
		RequestCanceled,
		// Token: 0x04001C50 RID: 7248
		ProtocolError,
		// Token: 0x04001C51 RID: 7249
		ConnectionClosed,
		// Token: 0x04001C52 RID: 7250
		TrustFailure,
		// Token: 0x04001C53 RID: 7251
		SecureChannelFailure,
		// Token: 0x04001C54 RID: 7252
		ServerProtocolViolation,
		// Token: 0x04001C55 RID: 7253
		KeepAliveFailure,
		// Token: 0x04001C56 RID: 7254
		Pending,
		// Token: 0x04001C57 RID: 7255
		Timeout,
		// Token: 0x04001C58 RID: 7256
		ProxyNameResolutionFailure,
		// Token: 0x04001C59 RID: 7257
		UnknownError,
		// Token: 0x04001C5A RID: 7258
		MessageLengthLimitExceeded,
		// Token: 0x04001C5B RID: 7259
		CacheEntryNotFound,
		// Token: 0x04001C5C RID: 7260
		RequestProhibitedByCachePolicy,
		// Token: 0x04001C5D RID: 7261
		RequestProhibitedByProxy
	}
}
