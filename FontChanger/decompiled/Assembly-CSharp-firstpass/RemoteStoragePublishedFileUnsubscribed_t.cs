using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000094 RID: 148
	[CallbackIdentity(1322)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStoragePublishedFileUnsubscribed_t
	{
		// Token: 0x040001B9 RID: 441
		public const int k_iCallback = 1322;

		// Token: 0x040001BA RID: 442
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001BB RID: 443
		public AppId_t m_nAppID;
	}
}
