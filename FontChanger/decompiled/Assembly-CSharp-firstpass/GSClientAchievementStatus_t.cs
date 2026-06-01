using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003E RID: 62
	[CallbackIdentity(206)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GSClientAchievementStatus_t
	{
		// Token: 0x04000063 RID: 99
		public const int k_iCallback = 206;

		// Token: 0x04000064 RID: 100
		public ulong m_SteamID;

		// Token: 0x04000065 RID: 101
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string m_pchAchievement;

		// Token: 0x04000066 RID: 102
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bUnlocked;
	}
}
