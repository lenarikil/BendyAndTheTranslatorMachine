using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B5 RID: 181
	[CallbackIdentity(154)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct EncryptedAppTicketResponse_t
	{
		// Token: 0x0400022D RID: 557
		public const int k_iCallback = 154;

		// Token: 0x0400022E RID: 558
		public EResult m_eResult;
	}
}
