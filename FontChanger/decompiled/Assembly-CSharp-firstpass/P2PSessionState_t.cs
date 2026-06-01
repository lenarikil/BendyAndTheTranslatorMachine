using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000121 RID: 289
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct P2PSessionState_t
	{
		// Token: 0x040006F5 RID: 1781
		public byte m_bConnectionActive;

		// Token: 0x040006F6 RID: 1782
		public byte m_bConnecting;

		// Token: 0x040006F7 RID: 1783
		public byte m_eP2PSessionError;

		// Token: 0x040006F8 RID: 1784
		public byte m_bUsingRelay;

		// Token: 0x040006F9 RID: 1785
		public int m_nBytesQueuedForSend;

		// Token: 0x040006FA RID: 1786
		public int m_nPacketsQueuedForSend;

		// Token: 0x040006FB RID: 1787
		public uint m_nRemoteIP;

		// Token: 0x040006FC RID: 1788
		public ushort m_nRemotePort;
	}
}
