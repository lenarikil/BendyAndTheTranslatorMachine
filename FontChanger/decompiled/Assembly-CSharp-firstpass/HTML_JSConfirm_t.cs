using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000056 RID: 86
	[CallbackIdentity(4515)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_JSConfirm_t
	{
		// Token: 0x040000D3 RID: 211
		public const int k_iCallback = 4515;

		// Token: 0x040000D4 RID: 212
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000D5 RID: 213
		public string pchMessage;
	}
}
