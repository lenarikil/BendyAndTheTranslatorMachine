using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000091 RID: 145
	[CallbackIdentity(1319)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageEnumerateWorkshopFilesResult_t
	{
		// Token: 0x040001A7 RID: 423
		public const int k_iCallback = 1319;

		// Token: 0x040001A8 RID: 424
		public EResult m_eResult;

		// Token: 0x040001A9 RID: 425
		public int m_nResultsReturned;

		// Token: 0x040001AA RID: 426
		public int m_nTotalResultCount;

		// Token: 0x040001AB RID: 427
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public PublishedFileId_t[] m_rgPublishedFileId;

		// Token: 0x040001AC RID: 428
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public float[] m_rgScore;

		// Token: 0x040001AD RID: 429
		public AppId_t m_nAppId;

		// Token: 0x040001AE RID: 430
		public uint m_unStartIndex;
	}
}
