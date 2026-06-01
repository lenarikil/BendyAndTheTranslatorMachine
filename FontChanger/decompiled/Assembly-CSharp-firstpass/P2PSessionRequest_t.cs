using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000080 RID: 128
	[CallbackIdentity(1202)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct P2PSessionRequest_t
	{
		// Token: 0x0400014F RID: 335
		public const int k_iCallback = 1202;

		// Token: 0x04000150 RID: 336
		public CSteamID m_steamIDRemote;
	}
}
