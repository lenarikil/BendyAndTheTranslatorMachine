using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000082 RID: 130
	[CallbackIdentity(1201)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct SocketStatusCallback_t
	{
		// Token: 0x04000154 RID: 340
		public const int k_iCallback = 1201;

		// Token: 0x04000155 RID: 341
		public SNetSocket_t m_hSocket;

		// Token: 0x04000156 RID: 342
		public SNetListenSocket_t m_hListenSocket;

		// Token: 0x04000157 RID: 343
		public CSteamID m_steamIDRemote;

		// Token: 0x04000158 RID: 344
		public int m_eSNetSocketState;
	}
}
