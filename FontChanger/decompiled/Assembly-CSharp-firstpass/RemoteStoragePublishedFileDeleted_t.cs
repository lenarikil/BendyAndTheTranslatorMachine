using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000095 RID: 149
	[CallbackIdentity(1323)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStoragePublishedFileDeleted_t
	{
		// Token: 0x040001BC RID: 444
		public const int k_iCallback = 1323;

		// Token: 0x040001BD RID: 445
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001BE RID: 446
		public AppId_t m_nAppID;
	}
}
