using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A5 RID: 165
	[CallbackIdentity(3405)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct ItemInstalled_t
	{
		// Token: 0x040001F8 RID: 504
		public const int k_iCallback = 3405;

		// Token: 0x040001F9 RID: 505
		public AppId_t m_unAppID;

		// Token: 0x040001FA RID: 506
		public PublishedFileId_t m_nPublishedFileId;
	}
}
