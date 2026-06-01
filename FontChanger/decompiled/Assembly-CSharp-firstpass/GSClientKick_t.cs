using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200003D RID: 61
	[CallbackIdentity(203)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct GSClientKick_t
	{
		// Token: 0x04000060 RID: 96
		public const int k_iCallback = 203;

		// Token: 0x04000061 RID: 97
		public CSteamID m_SteamID;

		// Token: 0x04000062 RID: 98
		public EDenyReason m_eDenyReason;
	}
}
