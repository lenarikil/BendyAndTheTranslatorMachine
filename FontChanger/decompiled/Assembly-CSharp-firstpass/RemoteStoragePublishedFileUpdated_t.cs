using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009C RID: 156
	[CallbackIdentity(1330)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStoragePublishedFileUpdated_t
	{
		// Token: 0x040001D9 RID: 473
		public const int k_iCallback = 1330;

		// Token: 0x040001DA RID: 474
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001DB RID: 475
		public AppId_t m_nAppID;

		// Token: 0x040001DC RID: 476
		public ulong m_ulUnused;
	}
}
