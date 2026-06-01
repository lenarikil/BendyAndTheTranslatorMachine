using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000064 RID: 100
	[CallbackIdentity(4703)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamInventoryEligiblePromoItemDefIDs_t
	{
		// Token: 0x04000104 RID: 260
		public const int k_iCallback = 4703;

		// Token: 0x04000105 RID: 261
		public EResult m_result;

		// Token: 0x04000106 RID: 262
		public CSteamID m_steamID;

		// Token: 0x04000107 RID: 263
		public int m_numEligiblePromoItemDefs;

		// Token: 0x04000108 RID: 264
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bCachedData;
	}
}
