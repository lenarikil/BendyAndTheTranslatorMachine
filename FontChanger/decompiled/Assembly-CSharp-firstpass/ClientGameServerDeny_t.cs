using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000B0 RID: 176
	[CallbackIdentity(113)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct ClientGameServerDeny_t
	{
		// Token: 0x0400021C RID: 540
		public const int k_iCallback = 113;

		// Token: 0x0400021D RID: 541
		public uint m_uAppID;

		// Token: 0x0400021E RID: 542
		public uint m_unGameServerIP;

		// Token: 0x0400021F RID: 543
		public ushort m_usGameServerPort;

		// Token: 0x04000220 RID: 544
		public ushort m_bSecure;

		// Token: 0x04000221 RID: 545
		public uint m_uReason;
	}
}
