using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000093 RID: 147
	[CallbackIdentity(1321)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStoragePublishedFileSubscribed_t
	{
		// Token: 0x040001B6 RID: 438
		public const int k_iCallback = 1321;

		// Token: 0x040001B7 RID: 439
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001B8 RID: 440
		public AppId_t m_nAppID;
	}
}
