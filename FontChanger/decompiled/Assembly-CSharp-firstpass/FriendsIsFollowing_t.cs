using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000036 RID: 54
	[CallbackIdentity(345)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct FriendsIsFollowing_t
	{
		// Token: 0x04000049 RID: 73
		public const int k_iCallback = 345;

		// Token: 0x0400004A RID: 74
		public EResult m_eResult;

		// Token: 0x0400004B RID: 75
		public CSteamID m_steamID;

		// Token: 0x0400004C RID: 76
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bIsFollowing;
	}
}
