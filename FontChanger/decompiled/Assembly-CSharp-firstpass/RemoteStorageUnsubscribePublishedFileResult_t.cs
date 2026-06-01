using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200008D RID: 141
	[CallbackIdentity(1315)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageUnsubscribePublishedFileResult_t
	{
		// Token: 0x04000183 RID: 387
		public const int k_iCallback = 1315;

		// Token: 0x04000184 RID: 388
		public EResult m_eResult;

		// Token: 0x04000185 RID: 389
		public PublishedFileId_t m_nPublishedFileId;
	}
}
