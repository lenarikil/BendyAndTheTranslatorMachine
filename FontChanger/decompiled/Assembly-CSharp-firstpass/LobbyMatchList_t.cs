using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200006C RID: 108
	[CallbackIdentity(510)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct LobbyMatchList_t
	{
		// Token: 0x0400012D RID: 301
		public const int k_iCallback = 510;

		// Token: 0x0400012E RID: 302
		public uint m_nLobbiesMatching;
	}
}
