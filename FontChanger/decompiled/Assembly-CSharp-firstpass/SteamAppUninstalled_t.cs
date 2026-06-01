using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000021 RID: 33
	[CallbackIdentity(3902)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamAppUninstalled_t
	{
		// Token: 0x04000005 RID: 5
		public const int k_iCallback = 3902;

		// Token: 0x04000006 RID: 6
		public AppId_t m_nAppID;
	}
}
