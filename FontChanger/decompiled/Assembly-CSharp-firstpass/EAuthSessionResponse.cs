using System;

namespace Steamworks
{
	// Token: 0x02000109 RID: 265
	public enum EAuthSessionResponse
	{
		// Token: 0x040005F7 RID: 1527
		k_EAuthSessionResponseOK,
		// Token: 0x040005F8 RID: 1528
		k_EAuthSessionResponseUserNotConnectedToSteam,
		// Token: 0x040005F9 RID: 1529
		k_EAuthSessionResponseNoLicenseOrExpired,
		// Token: 0x040005FA RID: 1530
		k_EAuthSessionResponseVACBanned,
		// Token: 0x040005FB RID: 1531
		k_EAuthSessionResponseLoggedInElseWhere,
		// Token: 0x040005FC RID: 1532
		k_EAuthSessionResponseVACCheckTimedOut,
		// Token: 0x040005FD RID: 1533
		k_EAuthSessionResponseAuthTicketCanceled,
		// Token: 0x040005FE RID: 1534
		k_EAuthSessionResponseAuthTicketInvalidAlreadyUsed,
		// Token: 0x040005FF RID: 1535
		k_EAuthSessionResponseAuthTicketInvalid,
		// Token: 0x04000600 RID: 1536
		k_EAuthSessionResponsePublisherIssuedBan
	}
}
