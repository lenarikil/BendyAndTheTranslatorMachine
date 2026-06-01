using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000068 RID: 104
	[CallbackIdentity(505)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LobbyDataUpdate_t
	{
		// Token: 0x0400011A RID: 282
		public const int k_iCallback = 505;

		// Token: 0x0400011B RID: 283
		public ulong m_ulSteamIDLobby;

		// Token: 0x0400011C RID: 284
		public ulong m_ulSteamIDMember;

		// Token: 0x0400011D RID: 285
		public byte m_bSuccess;
	}
}
