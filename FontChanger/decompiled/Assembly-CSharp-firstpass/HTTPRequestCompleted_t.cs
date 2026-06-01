using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005E RID: 94
	[CallbackIdentity(2101)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTTPRequestCompleted_t
	{
		// Token: 0x040000F0 RID: 240
		public const int k_iCallback = 2101;

		// Token: 0x040000F1 RID: 241
		public HTTPRequestHandle m_hRequest;

		// Token: 0x040000F2 RID: 242
		public ulong m_ulContextValue;

		// Token: 0x040000F3 RID: 243
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bRequestSuccessful;

		// Token: 0x040000F4 RID: 244
		public EHTTPStatusCode m_eStatusCode;

		// Token: 0x040000F5 RID: 245
		public uint m_unBodySize;
	}
}
