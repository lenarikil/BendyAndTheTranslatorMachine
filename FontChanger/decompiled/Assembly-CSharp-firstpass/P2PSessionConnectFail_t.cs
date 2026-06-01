using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000081 RID: 129
	[CallbackIdentity(1203)]
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct P2PSessionConnectFail_t
	{
		// Token: 0x04000151 RID: 337
		public const int k_iCallback = 1203;

		// Token: 0x04000152 RID: 338
		public CSteamID m_steamIDRemote;

		// Token: 0x04000153 RID: 339
		public byte m_eP2PSessionError;
	}
}
