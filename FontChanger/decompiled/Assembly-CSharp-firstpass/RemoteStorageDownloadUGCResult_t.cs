using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200008F RID: 143
	[CallbackIdentity(1317)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageDownloadUGCResult_t
	{
		// Token: 0x0400018A RID: 394
		public const int k_iCallback = 1317;

		// Token: 0x0400018B RID: 395
		public EResult m_eResult;

		// Token: 0x0400018C RID: 396
		public UGCHandle_t m_hFile;

		// Token: 0x0400018D RID: 397
		public AppId_t m_nAppID;

		// Token: 0x0400018E RID: 398
		public int m_nSizeInBytes;

		// Token: 0x0400018F RID: 399
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string m_pchFileName;

		// Token: 0x04000190 RID: 400
		public ulong m_ulSteamIDOwner;
	}
}
