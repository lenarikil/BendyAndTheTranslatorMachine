using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004C RID: 76
	[CallbackIdentity(4505)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_URLChanged_t
	{
		// Token: 0x040000A2 RID: 162
		public const int k_iCallback = 4505;

		// Token: 0x040000A3 RID: 163
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000A4 RID: 164
		public string pchURL;

		// Token: 0x040000A5 RID: 165
		public string pchPostData;

		// Token: 0x040000A6 RID: 166
		[MarshalAs(UnmanagedType.I1)]
		public bool bIsRedirect;

		// Token: 0x040000A7 RID: 167
		public string pchPageTitle;

		// Token: 0x040000A8 RID: 168
		[MarshalAs(UnmanagedType.I1)]
		public bool bNewNavigation;
	}
}
