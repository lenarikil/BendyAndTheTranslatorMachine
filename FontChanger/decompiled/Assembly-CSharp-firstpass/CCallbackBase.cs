using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200012A RID: 298
	[StructLayout(LayoutKind.Sequential)]
	internal class CCallbackBase
	{
		// Token: 0x04000734 RID: 1844
		public const byte k_ECallbackFlagsRegistered = 1;

		// Token: 0x04000735 RID: 1845
		public const byte k_ECallbackFlagsGameServer = 2;

		// Token: 0x04000736 RID: 1846
		public IntPtr m_vfptr;

		// Token: 0x04000737 RID: 1847
		public byte m_nCallbackFlags;

		// Token: 0x04000738 RID: 1848
		public int m_iCallback;
	}
}
