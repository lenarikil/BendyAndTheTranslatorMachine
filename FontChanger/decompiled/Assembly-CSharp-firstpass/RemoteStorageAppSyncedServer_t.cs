using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000084 RID: 132
	[CallbackIdentity(1302)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageAppSyncedServer_t
	{
		// Token: 0x0400015D RID: 349
		public const int k_iCallback = 1302;

		// Token: 0x0400015E RID: 350
		public AppId_t m_nAppID;

		// Token: 0x0400015F RID: 351
		public EResult m_eResult;

		// Token: 0x04000160 RID: 352
		public int m_unNumUploads;
	}
}
