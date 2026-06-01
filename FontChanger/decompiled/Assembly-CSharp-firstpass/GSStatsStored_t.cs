using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000046 RID: 70
	[CallbackIdentity(1801)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct GSStatsStored_t
	{
		// Token: 0x04000086 RID: 134
		public const int k_iCallback = 1801;

		// Token: 0x04000087 RID: 135
		public EResult m_eResult;

		// Token: 0x04000088 RID: 136
		public CSteamID m_steamIDUser;
	}
}
