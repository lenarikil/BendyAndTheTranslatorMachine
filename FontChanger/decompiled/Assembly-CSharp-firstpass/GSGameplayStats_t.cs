using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000040 RID: 64
	[CallbackIdentity(207)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GSGameplayStats_t
	{
		// Token: 0x04000069 RID: 105
		public const int k_iCallback = 207;

		// Token: 0x0400006A RID: 106
		public EResult m_eResult;

		// Token: 0x0400006B RID: 107
		public int m_nRank;

		// Token: 0x0400006C RID: 108
		public uint m_unTotalConnects;

		// Token: 0x0400006D RID: 109
		public uint m_unTotalMinutesPlayed;
	}
}
