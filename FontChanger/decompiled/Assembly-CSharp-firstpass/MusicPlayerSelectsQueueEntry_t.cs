using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007D RID: 125
	[CallbackIdentity(4012)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct MusicPlayerSelectsQueueEntry_t
	{
		// Token: 0x04000149 RID: 329
		public const int k_iCallback = 4012;

		// Token: 0x0400014A RID: 330
		public int nID;
	}
}
