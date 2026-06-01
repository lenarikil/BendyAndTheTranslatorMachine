using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000051 RID: 81
	[CallbackIdentity(4510)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_CanGoBackAndForward_t
	{
		// Token: 0x040000B7 RID: 183
		public const int k_iCallback = 4510;

		// Token: 0x040000B8 RID: 184
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000B9 RID: 185
		[MarshalAs(UnmanagedType.I1)]
		public bool bCanGoBack;

		// Token: 0x040000BA RID: 186
		[MarshalAs(UnmanagedType.I1)]
		public bool bCanGoForward;
	}
}
