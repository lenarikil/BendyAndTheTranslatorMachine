using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005D RID: 93
	[CallbackIdentity(4526)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_HideToolTip_t
	{
		// Token: 0x040000EE RID: 238
		public const int k_iCallback = 4526;

		// Token: 0x040000EF RID: 239
		public HHTMLBrowser unBrowserHandle;
	}
}
