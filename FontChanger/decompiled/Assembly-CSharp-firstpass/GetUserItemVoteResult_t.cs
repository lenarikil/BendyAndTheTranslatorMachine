using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A9 RID: 169
	[CallbackIdentity(3409)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GetUserItemVoteResult_t
	{
		// Token: 0x04000207 RID: 519
		public const int k_iCallback = 3409;

		// Token: 0x04000208 RID: 520
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000209 RID: 521
		public EResult m_eResult;

		// Token: 0x0400020A RID: 522
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVotedUp;

		// Token: 0x0400020B RID: 523
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVotedDown;

		// Token: 0x0400020C RID: 524
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVoteSkipped;
	}
}
