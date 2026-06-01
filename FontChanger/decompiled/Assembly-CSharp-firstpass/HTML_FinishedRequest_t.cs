using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004D RID: 77
	[CallbackIdentity(4506)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_FinishedRequest_t
	{
		// Token: 0x040000A9 RID: 169
		public const int k_iCallback = 4506;

		// Token: 0x040000AA RID: 170
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000AB RID: 171
		public string pchURL;

		// Token: 0x040000AC RID: 172
		public string pchPageTitle;
	}
}
