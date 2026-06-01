using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005A RID: 90
	[CallbackIdentity(4523)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_StatusText_t
	{
		// Token: 0x040000E5 RID: 229
		public const int k_iCallback = 4523;

		// Token: 0x040000E6 RID: 230
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000E7 RID: 231
		public string pchMsg;
	}
}
