using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009E RID: 158
	[CallbackIdentity(1332)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageFileReadAsyncComplete_t
	{
		// Token: 0x040001DF RID: 479
		public const int k_iCallback = 1332;

		// Token: 0x040001E0 RID: 480
		public SteamAPICall_t m_hFileReadAsync;

		// Token: 0x040001E1 RID: 481
		public EResult m_eResult;

		// Token: 0x040001E2 RID: 482
		public uint m_nOffset;

		// Token: 0x040001E3 RID: 483
		public uint m_cubRead;
	}
}
