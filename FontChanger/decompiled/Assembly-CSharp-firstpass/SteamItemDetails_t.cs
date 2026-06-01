using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000120 RID: 288
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamItemDetails_t
	{
		// Token: 0x040006F1 RID: 1777
		public SteamItemInstanceID_t m_itemId;

		// Token: 0x040006F2 RID: 1778
		public SteamItemDef_t m_iDefinition;

		// Token: 0x040006F3 RID: 1779
		public ushort m_unQuantity;

		// Token: 0x040006F4 RID: 1780
		public ushort m_unFlags;
	}
}
