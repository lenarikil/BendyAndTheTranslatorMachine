using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C4 RID: 196
	[CallbackIdentity(1112)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GlobalStatsReceived_t
	{
		// Token: 0x04000261 RID: 609
		public const int k_iCallback = 1112;

		// Token: 0x04000262 RID: 610
		public ulong m_nGameID;

		// Token: 0x04000263 RID: 611
		public EResult m_eResult;
	}
}
