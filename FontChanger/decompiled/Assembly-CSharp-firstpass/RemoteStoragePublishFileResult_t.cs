using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000088 RID: 136
	[CallbackIdentity(1309)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStoragePublishFileResult_t
	{
		// Token: 0x0400016E RID: 366
		public const int k_iCallback = 1309;

		// Token: 0x0400016F RID: 367
		public EResult m_eResult;

		// Token: 0x04000170 RID: 368
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000171 RID: 369
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
	}
}
