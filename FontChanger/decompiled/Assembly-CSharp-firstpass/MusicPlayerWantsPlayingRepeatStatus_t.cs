using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007F RID: 127
	[CallbackIdentity(4114)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct MusicPlayerWantsPlayingRepeatStatus_t
	{
		// Token: 0x0400014D RID: 333
		public const int k_iCallback = 4114;

		// Token: 0x0400014E RID: 334
		public int m_nPlayingRepeatStatus;
	}
}
