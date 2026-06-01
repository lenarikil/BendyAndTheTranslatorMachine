using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004B RID: 75
	[CallbackIdentity(4504)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_CloseBrowser_t
	{
		// Token: 0x040000A0 RID: 160
		public const int k_iCallback = 4504;

		// Token: 0x040000A1 RID: 161
		public HHTMLBrowser unBrowserHandle;
	}
}
