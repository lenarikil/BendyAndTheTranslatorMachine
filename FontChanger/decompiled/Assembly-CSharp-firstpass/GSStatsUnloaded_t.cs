using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000047 RID: 71
	[CallbackIdentity(1108)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GSStatsUnloaded_t
	{
		// Token: 0x04000089 RID: 137
		public const int k_iCallback = 1108;

		// Token: 0x0400008A RID: 138
		public CSteamID m_steamIDUser;
	}
}
