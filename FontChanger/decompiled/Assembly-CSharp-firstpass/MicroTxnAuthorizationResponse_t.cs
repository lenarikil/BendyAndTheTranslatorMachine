using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B4 RID: 180
	[CallbackIdentity(152)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct MicroTxnAuthorizationResponse_t
	{
		// Token: 0x04000229 RID: 553
		public const int k_iCallback = 152;

		// Token: 0x0400022A RID: 554
		public uint m_unAppID;

		// Token: 0x0400022B RID: 555
		public ulong m_ulOrderID;

		// Token: 0x0400022C RID: 556
		public byte m_bAuthorized;
	}
}
