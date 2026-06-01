using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200004A RID: 74
	[CallbackIdentity(4503)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_StartRequest_t
	{
		// Token: 0x0400009A RID: 154
		public const int k_iCallback = 4503;

		// Token: 0x0400009B RID: 155
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x0400009C RID: 156
		public string pchURL;

		// Token: 0x0400009D RID: 157
		public string pchTarget;

		// Token: 0x0400009E RID: 158
		public string pchPostData;

		// Token: 0x0400009F RID: 159
		[MarshalAs(UnmanagedType.I1)]
		public bool bIsRedirect;
	}
}
