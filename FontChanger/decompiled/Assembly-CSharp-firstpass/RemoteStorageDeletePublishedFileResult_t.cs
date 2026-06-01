using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000089 RID: 137
	[CallbackIdentity(1311)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageDeletePublishedFileResult_t
	{
		// Token: 0x04000172 RID: 370
		public const int k_iCallback = 1311;

		// Token: 0x04000173 RID: 371
		public EResult m_eResult;

		// Token: 0x04000174 RID: 372
		public PublishedFileId_t m_nPublishedFileId;
	}
}
