using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000054 RID: 84
	[CallbackIdentity(4513)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct HTML_LinkAtPosition_t
	{
		// Token: 0x040000C9 RID: 201
		public const int k_iCallback = 4513;

		// Token: 0x040000CA RID: 202
		public HHTMLBrowser unBrowserHandle;

		// Token: 0x040000CB RID: 203
		public uint x;

		// Token: 0x040000CC RID: 204
		public uint y;

		// Token: 0x040000CD RID: 205
		public string pchURL;

		// Token: 0x040000CE RID: 206
		[MarshalAs(UnmanagedType.I1)]
		public bool bInput;

		// Token: 0x040000CF RID: 207
		[MarshalAs(UnmanagedType.I1)]
		public bool bLiveLink;
	}
}
