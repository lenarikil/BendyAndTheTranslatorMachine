using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005F RID: 95
	[CallbackIdentity(2102)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTTPRequestHeadersReceived_t
	{
		// Token: 0x040000F6 RID: 246
		public const int k_iCallback = 2102;

		// Token: 0x040000F7 RID: 247
		public HTTPRequestHandle m_hRequest;

		// Token: 0x040000F8 RID: 248
		public ulong m_ulContextValue;
	}
}
