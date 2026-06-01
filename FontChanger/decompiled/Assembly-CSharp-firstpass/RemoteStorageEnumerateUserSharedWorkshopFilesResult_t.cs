using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000098 RID: 152
	[CallbackIdentity(1326)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageEnumerateUserSharedWorkshopFilesResult_t
	{
		// Token: 0x040001C6 RID: 454
		public const int k_iCallback = 1326;

		// Token: 0x040001C7 RID: 455
		public EResult m_eResult;

		// Token: 0x040001C8 RID: 456
		public int m_nResultsReturned;

		// Token: 0x040001C9 RID: 457
		public int m_nTotalResultCount;

		// Token: 0x040001CA RID: 458
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public PublishedFileId_t[] m_rgPublishedFileId;
	}
}
