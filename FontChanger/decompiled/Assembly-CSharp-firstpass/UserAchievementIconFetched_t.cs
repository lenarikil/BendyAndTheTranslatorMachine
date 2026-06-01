using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C1 RID: 193
	[CallbackIdentity(1109)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct UserAchievementIconFetched_t
	{
		// Token: 0x04000256 RID: 598
		public const int k_iCallback = 1109;

		// Token: 0x04000257 RID: 599
		public CGameID m_nGameID;

		// Token: 0x04000258 RID: 600
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string m_rgchAchievementName;

		// Token: 0x04000259 RID: 601
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bAchieved;

		// Token: 0x0400025A RID: 602
		public int m_nIconHandle;
	}
}
