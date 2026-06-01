using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000BA RID: 186
	[CallbackIdentity(1102)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct UserStatsStored_t
	{
		// Token: 0x0400023A RID: 570
		public const int k_iCallback = 1102;

		// Token: 0x0400023B RID: 571
		public ulong m_nGameID;

		// Token: 0x0400023C RID: 572
		public EResult m_eResult;
	}
}
