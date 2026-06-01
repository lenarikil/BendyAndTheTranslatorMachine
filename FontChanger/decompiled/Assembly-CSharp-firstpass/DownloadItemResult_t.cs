using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A6 RID: 166
	[CallbackIdentity(3406)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct DownloadItemResult_t
	{
		// Token: 0x040001FB RID: 507
		public const int k_iCallback = 3406;

		// Token: 0x040001FC RID: 508
		public AppId_t m_unAppID;

		// Token: 0x040001FD RID: 509
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001FE RID: 510
		public EResult m_eResult;
	}
}
