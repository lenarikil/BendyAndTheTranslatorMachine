using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006D RID: 109
	[CallbackIdentity(512)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LobbyKicked_t
	{
		// Token: 0x0400012F RID: 303
		public const int k_iCallback = 512;

		// Token: 0x04000130 RID: 304
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000131 RID: 305
		public ulong m_ulSteamIDAdmin;

		// Token: 0x04000132 RID: 306
		public byte m_bKickedDueToDisconnect;
	}
}
