using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000048 RID: 72
	[CallbackIdentity(4501)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_BrowserReady_t
	{
		// Token: 0x0400008B RID: 139
		public const int k_iCallback = 4501;

		// Token: 0x0400008C RID: 140
		public HHTMLBrowser unBrowserHandle;
	}
}
