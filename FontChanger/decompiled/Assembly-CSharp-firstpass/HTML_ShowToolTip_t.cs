using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200005B RID: 91
	[CallbackIdentity(4524)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_ShowToolTip_t
	{
		// Token: 0x040000E8 RID: 232
		public const int k_iCallback = 4524;

		// Token: 0x040000E9 RID: 233
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000EA RID: 234
		public string pchMsg;
	}
}
