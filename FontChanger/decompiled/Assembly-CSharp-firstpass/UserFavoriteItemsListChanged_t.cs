using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A7 RID: 167
	[CallbackIdentity(3407)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct UserFavoriteItemsListChanged_t
	{
		// Token: 0x040001FF RID: 511
		public const int k_iCallback = 3407;

		// Token: 0x04000200 RID: 512
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000201 RID: 513
		public EResult m_eResult;

		// Token: 0x04000202 RID: 514
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bWasAddRequest;
	}
}
