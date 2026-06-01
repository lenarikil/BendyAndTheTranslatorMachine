using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000055 RID: 85
	[CallbackIdentity(4514)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_JSAlert_t
	{
		// Token: 0x040000D0 RID: 208
		public const int k_iCallback = 4514;

		// Token: 0x040000D1 RID: 209
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000D2 RID: 210
		public string pchMessage;
	}
}
