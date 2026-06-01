using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BE RID: 190
	[CallbackIdentity(1106)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LeaderboardScoreUploaded_t
	{
		// Token: 0x0400024A RID: 586
		public const int k_iCallback = 1106;

		// Token: 0x0400024B RID: 587
		public byte m_bSuccess;

		// Token: 0x0400024C RID: 588
		public SteamLeaderboard_t m_hSteamLeaderboard;

		// Token: 0x0400024D RID: 589
		public int m_nScore;

		// Token: 0x0400024E RID: 590
		public byte m_bScoreChanged;

		// Token: 0x0400024F RID: 591
		public int m_nGlobalRankNew;

		// Token: 0x04000250 RID: 592
		public int m_nGlobalRankPrevious;
	}
}
