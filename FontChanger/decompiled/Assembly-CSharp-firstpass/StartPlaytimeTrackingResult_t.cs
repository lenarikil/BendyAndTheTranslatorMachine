using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AA RID: 170
	[CallbackIdentity(3410)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct StartPlaytimeTrackingResult_t
	{
		// Token: 0x0400020D RID: 525
		public const int k_iCallback = 3410;

		// Token: 0x0400020E RID: 526
		public EResult m_eResult;
	}
}
