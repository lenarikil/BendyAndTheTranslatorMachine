using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200011E RID: 286
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct FriendGameInfo_t
	{
		// Token: 0x040006EA RID: 1770
		public CGameID m_gameID;

		// Token: 0x040006EB RID: 1771
		public uint m_unGameIP;

		// Token: 0x040006EC RID: 1772
		public ushort m_usGamePort;

		// Token: 0x040006ED RID: 1773
		public ushort m_usQueryPort;

		// Token: 0x040006EE RID: 1774
		public CSteamID m_steamIDLobby;
	}
}
