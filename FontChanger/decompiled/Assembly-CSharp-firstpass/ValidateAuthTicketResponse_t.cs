using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B3 RID: 179
	[CallbackIdentity(143)]
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	public struct ValidateAuthTicketResponse_t
	{
		// Token: 0x04000225 RID: 549
		public const int k_iCallback = 143;

		// Token: 0x04000226 RID: 550
		public CSteamID m_SteamID;

		// Token: 0x04000227 RID: 551
		public EAuthSessionResponse m_eAuthSessionResponse;

		// Token: 0x04000228 RID: 552
		public CSteamID m_OwnerSteamID;
	}
}
