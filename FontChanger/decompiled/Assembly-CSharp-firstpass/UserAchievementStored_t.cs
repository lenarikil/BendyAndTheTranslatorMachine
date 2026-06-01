using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BB RID: 187
	[CallbackIdentity(1103)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct UserAchievementStored_t
	{
		// Token: 0x0400023D RID: 573
		public const int k_iCallback = 1103;

		// Token: 0x0400023E RID: 574
		public ulong m_nGameID;

		// Token: 0x0400023F RID: 575
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bGroupAchievement;

		// Token: 0x04000240 RID: 576
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string m_rgchAchievementName;

		// Token: 0x04000241 RID: 577
		public uint m_nCurProgress;

		// Token: 0x04000242 RID: 578
		public uint m_nMaxProgress;
	}
}
