using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B6 RID: 182
	[CallbackIdentity(163)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GetAuthSessionTicketResponse_t
	{
		// Token: 0x0400022F RID: 559
		public const int k_iCallback = 163;

		// Token: 0x04000230 RID: 560
		public HAuthTicket m_hAuthTicket;

		// Token: 0x04000231 RID: 561
		public EResult m_eResult;
	}
}
