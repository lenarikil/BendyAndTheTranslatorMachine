using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AB RID: 171
	[CallbackIdentity(3411)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct StopPlaytimeTrackingResult_t
	{
		// Token: 0x0400020F RID: 527
		public const int k_iCallback = 3411;

		// Token: 0x04000210 RID: 528
		public EResult m_eResult;
	}
}
