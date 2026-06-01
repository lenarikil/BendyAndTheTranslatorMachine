using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000050 RID: 80
	[CallbackIdentity(4509)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_SearchResults_t
	{
		// Token: 0x040000B3 RID: 179
		public const int k_iCallback = 4509;

		// Token: 0x040000B4 RID: 180
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000B5 RID: 181
		public uint unResults;

		// Token: 0x040000B6 RID: 182
		public uint unCurrentMatch;
	}
}
