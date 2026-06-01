using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000092 RID: 146
	[CallbackIdentity(1320)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageGetPublishedItemVoteDetailsResult_t
	{
		// Token: 0x040001AF RID: 431
		public const int k_iCallback = 1320;

		// Token: 0x040001B0 RID: 432
		public EResult m_eResult;

		// Token: 0x040001B1 RID: 433
		public PublishedFileId_t m_unPublishedFileId;

		// Token: 0x040001B2 RID: 434
		public int m_nVotesFor;

		// Token: 0x040001B3 RID: 435
		public int m_nVotesAgainst;

		// Token: 0x040001B4 RID: 436
		public int m_nReports;

		// Token: 0x040001B5 RID: 437
		public float m_fScore;
	}
}
