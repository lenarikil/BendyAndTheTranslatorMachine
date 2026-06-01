using System;

namespace Steamworks
{
	// Token: 0x020000FF RID: 255
	public enum ESteamAPICallFailure
	{
		// Token: 0x0400054F RID: 1359
		k_ESteamAPICallFailureNone = -1,
		// Token: 0x04000550 RID: 1360
		k_ESteamAPICallFailureSteamGone,
		// Token: 0x04000551 RID: 1361
		k_ESteamAPICallFailureNetworkFailure,
		// Token: 0x04000552 RID: 1362
		k_ESteamAPICallFailureInvalidHandle,
		// Token: 0x04000553 RID: 1363
		k_ESteamAPICallFailureMismatchedCallback
	}
}
