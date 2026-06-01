using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000027 RID: 39
	[CallbackIdentity(304)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct PersonaStateChange_t
	{
		// Token: 0x04000017 RID: 23
		public const int k_iCallback = 304;

		// Token: 0x04000018 RID: 24
		public ulong m_ulSteamID;

		// Token: 0x04000019 RID: 25
		public EPersonaChange m_nChangeFlags;
	}
}
