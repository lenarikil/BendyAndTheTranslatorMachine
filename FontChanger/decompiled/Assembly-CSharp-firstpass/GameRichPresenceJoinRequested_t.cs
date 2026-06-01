using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200002E RID: 46
	[CallbackIdentity(337)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GameRichPresenceJoinRequested_t
	{
		// Token: 0x0400002E RID: 46
		public const int k_iCallback = 337;

		// Token: 0x0400002F RID: 47
		public CSteamID m_steamIDFriend;

		// Token: 0x04000030 RID: 48
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string m_rgchConnect;
	}
}
