using System;

namespace Steamworks
{
	// Token: 0x02000107 RID: 263
	public enum EDenyReason
	{
		// Token: 0x040005DF RID: 1503
		k_EDenyInvalid,
		// Token: 0x040005E0 RID: 1504
		k_EDenyInvalidVersion,
		// Token: 0x040005E1 RID: 1505
		k_EDenyGeneric,
		// Token: 0x040005E2 RID: 1506
		k_EDenyNotLoggedOn,
		// Token: 0x040005E3 RID: 1507
		k_EDenyNoLicense,
		// Token: 0x040005E4 RID: 1508
		k_EDenyCheater,
		// Token: 0x040005E5 RID: 1509
		k_EDenyLoggedInElseWhere,
		// Token: 0x040005E6 RID: 1510
		k_EDenyUnknownText,
		// Token: 0x040005E7 RID: 1511
		k_EDenyIncompatibleAnticheat,
		// Token: 0x040005E8 RID: 1512
		k_EDenyMemoryCorruption,
		// Token: 0x040005E9 RID: 1513
		k_EDenyIncompatibleSoftware,
		// Token: 0x040005EA RID: 1514
		k_EDenySteamConnectionLost,
		// Token: 0x040005EB RID: 1515
		k_EDenySteamConnectionError,
		// Token: 0x040005EC RID: 1516
		k_EDenySteamResponseTimedOut,
		// Token: 0x040005ED RID: 1517
		k_EDenySteamValidationStalled,
		// Token: 0x040005EE RID: 1518
		k_EDenySteamOwnerLeftGuestUser
	}
}
