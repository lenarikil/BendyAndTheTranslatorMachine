using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000C2 RID: 194
	[CallbackIdentity(1110)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GlobalAchievementPercentagesReady_t
	{
		// Token: 0x0400025B RID: 603
		public const int k_iCallback = 1110;

		// Token: 0x0400025C RID: 604
		public ulong m_nGameID;

		// Token: 0x0400025D RID: 605
		public EResult m_eResult;
	}
}
