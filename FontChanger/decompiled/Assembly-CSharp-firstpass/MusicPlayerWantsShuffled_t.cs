using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007A RID: 122
	[CallbackIdentity(4109)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct MusicPlayerWantsShuffled_t
	{
		// Token: 0x04000143 RID: 323
		public const int k_iCallback = 4109;

		// Token: 0x04000144 RID: 324
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bShuffled;
	}
}
