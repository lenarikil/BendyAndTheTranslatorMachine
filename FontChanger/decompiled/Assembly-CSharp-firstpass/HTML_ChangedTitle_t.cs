using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004F RID: 79
	[CallbackIdentity(4508)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_ChangedTitle_t
	{
		// Token: 0x040000B0 RID: 176
		public const int k_iCallback = 4508;

		// Token: 0x040000B1 RID: 177
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000B2 RID: 178
		public string pchTitle;
	}
}
