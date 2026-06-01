using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000052 RID: 82
	[CallbackIdentity(4511)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_HorizontalScroll_t
	{
		// Token: 0x040000BB RID: 187
		public const int k_iCallback = 4511;

		// Token: 0x040000BC RID: 188
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000BD RID: 189
		public uint unScrollMax;

		// Token: 0x040000BE RID: 190
		public uint unScrollCurrent;

		// Token: 0x040000BF RID: 191
		public float flPageScale;

		// Token: 0x040000C0 RID: 192
		[MarshalAs(UnmanagedType.I1)]
		public bool bVisible;

		// Token: 0x040000C1 RID: 193
		public uint unPageSize;
	}
}
