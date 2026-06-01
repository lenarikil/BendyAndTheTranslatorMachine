using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006B RID: 107
	[CallbackIdentity(509)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LobbyGameCreated_t
	{
		// Token: 0x04000128 RID: 296
		public const int k_iCallback = 509;

		// Token: 0x04000129 RID: 297
		public ulong m_ulSteamIDLobby;

		// Token: 0x0400012A RID: 298
		public ulong m_ulSteamIDGameServer;

		// Token: 0x0400012B RID: 299
		public uint m_unIP;

		// Token: 0x0400012C RID: 300
		public ushort m_usPort;
	}
}
