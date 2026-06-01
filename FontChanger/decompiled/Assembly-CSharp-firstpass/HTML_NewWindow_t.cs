using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000058 RID: 88
	[CallbackIdentity(4521)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_NewWindow_t
	{
		// Token: 0x040000DA RID: 218
		public const int k_iCallback = 4521;

		// Token: 0x040000DB RID: 219
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000DC RID: 220
		public string pchURL;

		// Token: 0x040000DD RID: 221
		public uint unX;

		// Token: 0x040000DE RID: 222
		public uint unY;

		// Token: 0x040000DF RID: 223
		public uint unWide;

		// Token: 0x040000E0 RID: 224
		public uint unTall;

		// Token: 0x040000E1 RID: 225
		public HHTMLBrowser unNewWindow_BrowserHandle;
	}
}
