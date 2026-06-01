using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000096 RID: 150
	[CallbackIdentity(1324)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageUpdateUserPublishedItemVoteResult_t
	{
		// Token: 0x040001BF RID: 447
		public const int k_iCallback = 1324;

		// Token: 0x040001C0 RID: 448
		public EResult m_eResult;

		// Token: 0x040001C1 RID: 449
		public PublishedFileId_t m_nPublishedFileId;
	}
}
