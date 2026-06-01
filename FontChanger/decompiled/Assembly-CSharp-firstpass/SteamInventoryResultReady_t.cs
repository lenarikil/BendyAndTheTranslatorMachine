using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000061 RID: 97
	[CallbackIdentity(4700)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamInventoryResultReady_t
	{
		// Token: 0x040000FE RID: 254
		public const int k_iCallback = 4700;

		// Token: 0x040000FF RID: 255
		public SteamInventoryResult_t m_handle;

		// Token: 0x04000100 RID: 256
		public EResult m_result;
	}
}
