using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000AC RID: 172
	[CallbackIdentity(2501)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct SteamUnifiedMessagesSendMethodResult_t
	{
		// Token: 0x04000211 RID: 529
		public const int k_iCallback = 2501;

		// Token: 0x04000212 RID: 530
		public ClientUnifiedMessageHandle m_hHandle;

		// Token: 0x04000213 RID: 531
		public ulong m_unContext;

		// Token: 0x04000214 RID: 532
		public EResult m_eResult;

		// Token: 0x04000215 RID: 533
		public uint m_unResponseSize;
	}
}
