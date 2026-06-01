using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000060 RID: 96
	[CallbackIdentity(2103)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTTPRequestDataReceived_t
	{
		// Token: 0x040000F9 RID: 249
		public const int k_iCallback = 2103;

		// Token: 0x040000FA RID: 250
		public HTTPRequestHandle m_hRequest;

		// Token: 0x040000FB RID: 251
		public ulong m_ulContextValue;

		// Token: 0x040000FC RID: 252
		public uint m_cOffset;

		// Token: 0x040000FD RID: 253
		public uint m_cBytesReceived;
	}
}
