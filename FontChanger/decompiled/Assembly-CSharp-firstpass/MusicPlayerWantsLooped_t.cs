using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200007B RID: 123
	[CallbackIdentity(4110)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct MusicPlayerWantsLooped_t
	{
		// Token: 0x04000145 RID: 325
		public const int k_iCallback = 4110;

		// Token: 0x04000146 RID: 326
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bLooped;
	}
}
