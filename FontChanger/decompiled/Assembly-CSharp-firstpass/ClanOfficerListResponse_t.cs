using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200002C RID: 44
	[CallbackIdentity(335)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct ClanOfficerListResponse_t
	{
		// Token: 0x04000027 RID: 39
		public const int k_iCallback = 335;

		// Token: 0x04000028 RID: 40
		public CSteamID m_steamIDClan;

		// Token: 0x04000029 RID: 41
		public int m_cOfficers;

		// Token: 0x0400002A RID: 42
		public byte m_bSuccess;
	}
}
