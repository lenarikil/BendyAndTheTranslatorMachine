using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000039 RID: 57
	[CallbackIdentity(1701)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GCMessageAvailable_t
	{
		// Token: 0x04000056 RID: 86
		public const int k_iCallback = 1701;

		// Token: 0x04000057 RID: 87
		public uint m_nMessageSize;
	}
}
