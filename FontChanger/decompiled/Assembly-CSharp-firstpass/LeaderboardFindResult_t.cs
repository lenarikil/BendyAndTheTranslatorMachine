using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BC RID: 188
	[CallbackIdentity(1104)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LeaderboardFindResult_t
	{
		// Token: 0x04000243 RID: 579
		public const int k_iCallback = 1104;

		// Token: 0x04000244 RID: 580
		public SteamLeaderboard_t m_hSteamLeaderboard;

		// Token: 0x04000245 RID: 581
		public byte m_bLeaderboardFound;
	}
}
