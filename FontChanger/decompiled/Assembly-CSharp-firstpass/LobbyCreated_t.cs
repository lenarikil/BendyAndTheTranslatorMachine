using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006E RID: 110
	[CallbackIdentity(513)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LobbyCreated_t
	{
		// Token: 0x04000133 RID: 307
		public const int k_iCallback = 513;

		// Token: 0x04000134 RID: 308
		public EResult m_eResult;

		// Token: 0x04000135 RID: 309
		public ulong m_ulSteamIDLobby;
	}
}
