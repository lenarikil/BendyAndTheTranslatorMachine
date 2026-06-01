using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A3 RID: 163
	[CallbackIdentity(3403)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct CreateItemResult_t
	{
		// Token: 0x040001F1 RID: 497
		public const int k_iCallback = 3403;

		// Token: 0x040001F2 RID: 498
		public EResult m_eResult;

		// Token: 0x040001F3 RID: 499
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001F4 RID: 500
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUserNeedsToAcceptWorkshopLegalAgreement;
	}
}
