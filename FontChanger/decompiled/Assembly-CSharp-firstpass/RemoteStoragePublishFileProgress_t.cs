using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009B RID: 155
	[CallbackIdentity(1329)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStoragePublishFileProgress_t
	{
		// Token: 0x040001D6 RID: 470
		public const int k_iCallback = 1329;

		// Token: 0x040001D7 RID: 471
		public double m_dPercentFile;

		// Token: 0x040001D8 RID: 472
		[MarshalAs(UnmanagedType.I1)]
		public bool m_bPreview;
	}
}
