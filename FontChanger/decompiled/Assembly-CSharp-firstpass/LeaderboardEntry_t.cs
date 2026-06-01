using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000125 RID: 293
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LeaderboardEntry_t
	{
		// Token: 0x0400071D RID: 1821
		public CSteamID m_steamIDUser;

		// Token: 0x0400071E RID: 1822
		public int m_nGlobalRank;

		// Token: 0x0400071F RID: 1823
		public int m_nScore;

		// Token: 0x04000720 RID: 1824
		public int m_cDetails;

		// Token: 0x04000721 RID: 1825
		public UGCHandle_t m_hUGC;
	}
}
