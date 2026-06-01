using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005C RID: 92
	[CallbackIdentity(4525)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_UpdateToolTip_t
	{
		// Token: 0x040000EB RID: 235
		public const int k_iCallback = 4525;

		// Token: 0x040000EC RID: 236
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000ED RID: 237
		public string pchMsg;
	}
}
