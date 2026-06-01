using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000042 RID: 66
	[CallbackIdentity(209)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GSReputation_t
	{
		// Token: 0x04000073 RID: 115
		public const int k_iCallback = 209;

		// Token: 0x04000074 RID: 116
		public EResult m_eResult;

		// Token: 0x04000075 RID: 117
		public uint m_unReputationScore;

		// Token: 0x04000076 RID: 118
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bBanned;

		// Token: 0x04000077 RID: 119
		public uint m_unBannedIP;

		// Token: 0x04000078 RID: 120
		public ushort m_usBannedPort;

		// Token: 0x04000079 RID: 121
		public ulong m_ulBannedGameID;

		// Token: 0x0400007A RID: 122
		public uint m_unBanExpires;
	}
}
