using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000041 RID: 65
	[CallbackIdentity(208)]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct GSClientGroupStatus_t
	{
		// Token: 0x0400006E RID: 110
		public const int k_iCallback = 208;

		// Token: 0x0400006F RID: 111
		public CSteamID m_SteamIDUser;

		// Token: 0x04000070 RID: 112
		public CSteamID m_SteamIDGroup;

		// Token: 0x04000071 RID: 113
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bMember;

		// Token: 0x04000072 RID: 114
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bOfficer;
	}
}
