using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BF RID: 191
	[CallbackIdentity(1107)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct NumberOfCurrentPlayers_t
	{
		// Token: 0x04000251 RID: 593
		public const int k_iCallback = 1107;

		// Token: 0x04000252 RID: 594
		public byte m_bSuccess;

		// Token: 0x04000253 RID: 595
		public int m_cPlayers;
	}
}
