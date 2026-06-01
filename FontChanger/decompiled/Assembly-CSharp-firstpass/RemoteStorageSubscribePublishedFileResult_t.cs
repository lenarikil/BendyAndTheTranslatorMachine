using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200008B RID: 139
	[CallbackIdentity(1313)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageSubscribePublishedFileResult_t
	{
		// Token: 0x0400017A RID: 378
		public const int k_iCallback = 1313;

		// Token: 0x0400017B RID: 379
		public EResult m_eResult;

		// Token: 0x0400017C RID: 380
		public PublishedFileId_t m_nPublishedFileId;
	}
}
