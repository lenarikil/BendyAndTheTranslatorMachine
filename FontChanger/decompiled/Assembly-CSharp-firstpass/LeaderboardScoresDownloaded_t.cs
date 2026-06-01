using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BD RID: 189
	[CallbackIdentity(1105)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LeaderboardScoresDownloaded_t
	{
		// Token: 0x04000246 RID: 582
		public const int k_iCallback = 1105;

		// Token: 0x04000247 RID: 583
		public SteamLeaderboard_t m_hSteamLeaderboard;

		// Token: 0x04000248 RID: 584
		public SteamLeaderboardEntries_t m_hSteamLeaderboardEntries;

		// Token: 0x04000249 RID: 585
		public int m_cEntryCount;
	}
}
