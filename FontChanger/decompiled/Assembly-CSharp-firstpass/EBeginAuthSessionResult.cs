using System;

namespace Steamworks
{
	// Token: 0x02000108 RID: 264
	public enum EBeginAuthSessionResult
	{
		// Token: 0x040005F0 RID: 1520
		k_EBeginAuthSessionResultOK,
		// Token: 0x040005F1 RID: 1521
		k_EBeginAuthSessionResultInvalidTicket,
		// Token: 0x040005F2 RID: 1522
		k_EBeginAuthSessionResultDuplicateRequest,
		// Token: 0x040005F3 RID: 1523
		k_EBeginAuthSessionResultInvalidVersion,
		// Token: 0x040005F4 RID: 1524
		k_EBeginAuthSessionResultGameMismatch,
		// Token: 0x040005F5 RID: 1525
		k_EBeginAuthSessionResultExpiredTicket
	}
}
