using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A2 RID: 162
	[CallbackIdentity(3402)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamUGCRequestUGCDetailsResult_t
	{
		// Token: 0x040001EE RID: 494
		public const int k_iCallback = 3402;

		// Token: 0x040001EF RID: 495
		public SteamUGCDetails_t m_details;

		// Token: 0x040001F0 RID: 496
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bCachedData;
	}
}
