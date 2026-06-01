using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000A1 RID: 161
	[CallbackIdentity(3401)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamUGCQueryCompleted_t
	{
		// Token: 0x040001E8 RID: 488
		public const int k_iCallback = 3401;

		// Token: 0x040001E9 RID: 489
		public UGCQueryHandle_t m_handle;

		// Token: 0x040001EA RID: 490
		public EResult m_eResult;

		// Token: 0x040001EB RID: 491
		public uint m_unNumResultsReturned;

		// Token: 0x040001EC RID: 492
		public uint m_unTotalMatchingResults;

		// Token: 0x040001ED RID: 493
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bCachedData;
	}
}
