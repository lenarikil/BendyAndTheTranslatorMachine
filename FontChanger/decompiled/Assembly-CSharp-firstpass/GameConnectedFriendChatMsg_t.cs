using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000034 RID: 52
	[CallbackIdentity(343)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct GameConnectedFriendChatMsg_t
	{
		// Token: 0x04000042 RID: 66
		public const int k_iCallback = 343;

		// Token: 0x04000043 RID: 67
		public CSteamID m_steamIDUser;

		// Token: 0x04000044 RID: 68
		public int m_iMessageID;
	}
}
