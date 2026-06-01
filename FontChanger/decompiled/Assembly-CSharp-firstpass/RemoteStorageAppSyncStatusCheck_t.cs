using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000086 RID: 134
	[CallbackIdentity(1305)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageAppSyncStatusCheck_t
	{
		// Token: 0x04000167 RID: 359
		public const int k_iCallback = 1305;

		// Token: 0x04000168 RID: 360
		public AppId_t m_nAppID;

		// Token: 0x04000169 RID: 361
		public EResult m_eResult;
	}
}
