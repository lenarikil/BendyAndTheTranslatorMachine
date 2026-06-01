using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000067 RID: 103
	[CallbackIdentity(504)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LobbyEnter_t
	{
		// Token: 0x04000115 RID: 277
		public const int k_iCallback = 504;

		// Token: 0x04000116 RID: 278
		public ulong m_ulSteamIDLobby;

		// Token: 0x04000117 RID: 279
		public uint m_rgfChatPermissions;

		// Token: 0x04000118 RID: 280
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bLocked;

		// Token: 0x04000119 RID: 281
		public uint m_EChatRoomEnterResponse;
	}
}
