using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A8 RID: 168
	[CallbackIdentity(3408)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SetUserItemVoteResult_t
	{
		// Token: 0x04000203 RID: 515
		public const int k_iCallback = 3408;

		// Token: 0x04000204 RID: 516
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x04000205 RID: 517
		public EResult m_eResult;

		// Token: 0x04000206 RID: 518
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bVoteUp;
	}
}
