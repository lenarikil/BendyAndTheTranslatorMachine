using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009F RID: 159
	[CallbackIdentity(2301)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct ScreenshotReady_t
	{
		// Token: 0x040001E4 RID: 484
		public const int k_iCallback = 2301;

		// Token: 0x040001E5 RID: 485
		public ScreenshotHandle m_hLocal;

		// Token: 0x040001E6 RID: 486
		public EResult m_eResult;
	}
}
