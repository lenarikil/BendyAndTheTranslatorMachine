using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000053 RID: 83
	[CallbackIdentity(4512)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_VerticalScroll_t
	{
		// Token: 0x040000C2 RID: 194
		public const int k_iCallback = 4512;

		// Token: 0x040000C3 RID: 195
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000C4 RID: 196
		public uint unScrollMax;

		// Token: 0x040000C5 RID: 197
		public uint unScrollCurrent;

		// Token: 0x040000C6 RID: 198
		public float flPageScale;

		// Token: 0x040000C7 RID: 199
		[MarshalAs(UnmanagedType.I1)]
		public bool bVisible;

		// Token: 0x040000C8 RID: 200
		public uint unPageSize;
	}
}
