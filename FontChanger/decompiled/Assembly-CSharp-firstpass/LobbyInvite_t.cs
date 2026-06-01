using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000066 RID: 102
	[CallbackIdentity(503)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LobbyInvite_t
	{
		// Token: 0x04000111 RID: 273
		public const int k_iCallback = 503;

		// Token: 0x04000112 RID: 274
		public ulong m_ulSteamIDUser;

		// Token: 0x04000113 RID: 275
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000114 RID: 276
		public ulong m_ulGameID;
	}
}
