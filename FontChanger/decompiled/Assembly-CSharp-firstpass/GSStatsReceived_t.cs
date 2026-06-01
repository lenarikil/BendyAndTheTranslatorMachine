using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000045 RID: 69
	[CallbackIdentity(1800)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct GSStatsReceived_t
	{
		// Token: 0x04000083 RID: 131
		public const int k_iCallback = 1800;

		// Token: 0x04000084 RID: 132
		public EResult m_eResult;

		// Token: 0x04000085 RID: 133
		public CSteamID m_steamIDUser;
	}
}
