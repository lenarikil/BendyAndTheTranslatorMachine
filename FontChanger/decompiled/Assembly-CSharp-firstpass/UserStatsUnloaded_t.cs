using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C0 RID: 192
	[CallbackIdentity(1108)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct UserStatsUnloaded_t
	{
		// Token: 0x04000254 RID: 596
		public const int k_iCallback = 1108;

		// Token: 0x04000255 RID: 597
		public CSteamID m_steamIDUser;
	}
}
