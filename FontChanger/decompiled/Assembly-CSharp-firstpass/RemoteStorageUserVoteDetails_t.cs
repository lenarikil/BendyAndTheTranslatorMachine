using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000097 RID: 151
	[CallbackIdentity(1325)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageUserVoteDetails_t
	{
		// Token: 0x040001C2 RID: 450
		public const int k_iCallback = 1325;

		// Token: 0x040001C3 RID: 451
		public EResult m_eResult;

		// Token: 0x040001C4 RID: 452
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001C5 RID: 453
		public EWorkshopVote m_eVote;
	}
}
