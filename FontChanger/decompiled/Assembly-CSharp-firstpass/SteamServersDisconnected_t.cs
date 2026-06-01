using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AF RID: 175
	[CallbackIdentity(103)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamServersDisconnected_t
	{
		// Token: 0x0400021A RID: 538
		public const int k_iCallback = 103;

		// Token: 0x0400021B RID: 539
		public EResult m_eResult;
	}
}
