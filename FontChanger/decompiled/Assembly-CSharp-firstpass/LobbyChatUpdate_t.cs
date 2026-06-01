using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000069 RID: 105
	[CallbackIdentity(506)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LobbyChatUpdate_t
	{
		// Token: 0x0400011E RID: 286
		public const int k_iCallback = 506;

		// Token: 0x0400011F RID: 287
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000120 RID: 288
		public ulong m_ulSteamIDUserChanged;

		// Token: 0x04000121 RID: 289
		public ulong m_ulSteamIDMakingChange;

		// Token: 0x04000122 RID: 290
		public uint m_rgfChatMemberStateChange;
	}
}
