using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200008A RID: 138
	[CallbackIdentity(1312)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageEnumerateUserPublishedFilesResult_t
	{
		// Token: 0x04000175 RID: 373
		public const int k_iCallback = 1312;

		// Token: 0x04000176 RID: 374
		public EResult m_eResult;

		// Token: 0x04000177 RID: 375
		public int m_nResultsReturned;

		// Token: 0x04000178 RID: 376
		public int m_nTotalResultCount;

		// Token: 0x04000179 RID: 377
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public PublishedFileId_t[] m_rgPublishedFileId;
	}
}
