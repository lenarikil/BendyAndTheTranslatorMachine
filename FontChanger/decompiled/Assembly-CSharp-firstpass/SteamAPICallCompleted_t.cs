using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C7 RID: 199
	[CallbackIdentity(703)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamAPICallCompleted_t
	{
		// Token: 0x04000267 RID: 615
		public const int k_iCallback = 703;

		// Token: 0x04000268 RID: 616
		public SteamAPICall_t m_hAsyncCall;

		// Token: 0x04000269 RID: 617
		public int m_iCallback;

		// Token: 0x0400026A RID: 618
		public uint m_cubParam;
	}
}
