using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006A RID: 106
	[CallbackIdentity(507)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LobbyChatMsg_t
	{
		// Token: 0x04000123 RID: 291
		public const int k_iCallback = 507;

		// Token: 0x04000124 RID: 292
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000125 RID: 293
		public ulong m_ulSteamIDUser;

		// Token: 0x04000126 RID: 294
		public byte m_eChatEntryType;

		// Token: 0x04000127 RID: 295
		public uint m_iChatID;
	}
}
