using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000124 RID: 292
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct CallbackMsg_t
	{
		// Token: 0x04000719 RID: 1817
		public int m_hSteamUser;

		// Token: 0x0400071A RID: 1818
		public int m_iCallback;

		// Token: 0x0400071B RID: 1819
		public IntPtr m_pubParam;

		// Token: 0x0400071C RID: 1820
		public int m_cubParam;
	}
}
