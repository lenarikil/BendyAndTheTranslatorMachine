using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003B RID: 59
	[CallbackIdentity(201)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GSClientApprove_t
	{
		// Token: 0x04000059 RID: 89
		public const int k_iCallback = 201;

		// Token: 0x0400005A RID: 90
		public CSteamID m_SteamID;

		// Token: 0x0400005B RID: 91
		public CSteamID m_OwnerSteamID;
	}
}
