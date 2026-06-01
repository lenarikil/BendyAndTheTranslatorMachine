using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200002A RID: 42
	[CallbackIdentity(333)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GameLobbyJoinRequested_t
	{
		// Token: 0x0400001F RID: 31
		public const int k_iCallback = 333;

		// Token: 0x04000020 RID: 32
		public CSteamID m_steamIDLobby;

		// Token: 0x04000021 RID: 33
		public CSteamID m_steamIDFriend;
	}
}
