using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C3 RID: 195
	[CallbackIdentity(1111)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LeaderboardUGCSet_t
	{
		// Token: 0x0400025E RID: 606
		public const int k_iCallback = 1111;

		// Token: 0x0400025F RID: 607
		public EResult m_eResult;

		// Token: 0x04000260 RID: 608
		public SteamLeaderboard_t m_hSteamLeaderboard;
	}
}
