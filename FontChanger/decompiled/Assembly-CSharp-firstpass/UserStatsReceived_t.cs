using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B9 RID: 185
	[CallbackIdentity(1101)]
	[StructLayout(LayoutKind.Explicit, Pack = 8)]
	public struct UserStatsReceived_t
	{
		// Token: 0x04000236 RID: 566
		public const int k_iCallback = 1101;

		// Token: 0x04000237 RID: 567
		[FieldOffset(0)]
		public ulong m_nGameID;

		// Token: 0x04000238 RID: 568
		[FieldOffset(8)]
		public EResult m_eResult;

		// Token: 0x04000239 RID: 569
		[FieldOffset(12)]
		public CSteamID m_steamIDUser;
	}
}
