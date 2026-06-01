using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200008E RID: 142
	[CallbackIdentity(1316)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageUpdatePublishedFileResult_t
	{
		// Token: 0x04000186 RID: 390
		public const int k_iCallback = 1316;

		// Token: 0x04000187 RID: 391
		public EResult m_eResult;

		// Token: 0x04000188 RID: 392
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000189 RID: 393
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
	}
}
