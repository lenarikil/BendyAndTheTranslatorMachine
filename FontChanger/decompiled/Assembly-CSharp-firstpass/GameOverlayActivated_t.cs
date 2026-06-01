using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000028 RID: 40
	[CallbackIdentity(331)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct GameOverlayActivated_t
	{
		// Token: 0x0400001A RID: 26
		public const int k_iCallback = 331;

		// Token: 0x0400001B RID: 27
		public byte m_bActive;
	}
}
