using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000083 RID: 131
	[CallbackIdentity(1301)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageAppSyncedClient_t
	{
		// Token: 0x04000159 RID: 345
		public const int k_iCallback = 1301;

		// Token: 0x0400015A RID: 346
		public AppId_t m_nAppID;

		// Token: 0x0400015B RID: 347
		public EResult m_eResult;

		// Token: 0x0400015C RID: 348
		public int m_unNumDownloads;
	}
}
