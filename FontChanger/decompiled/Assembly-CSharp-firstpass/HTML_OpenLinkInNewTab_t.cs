using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004E RID: 78
	[CallbackIdentity(4507)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_OpenLinkInNewTab_t
	{
		// Token: 0x040000AD RID: 173
		public const int k_iCallback = 4507;

		// Token: 0x040000AE RID: 174
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000AF RID: 175
		public string pchURL;
	}
}
