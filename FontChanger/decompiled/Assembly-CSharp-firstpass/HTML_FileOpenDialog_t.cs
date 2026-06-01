using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000057 RID: 87
	[CallbackIdentity(4516)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_FileOpenDialog_t
	{
		// Token: 0x040000D6 RID: 214
		public const int k_iCallback = 4516;

		// Token: 0x040000D7 RID: 215
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000D8 RID: 216
		public string pchTitle;

		// Token: 0x040000D9 RID: 217
		public string pchInitialFile;
	}
}
