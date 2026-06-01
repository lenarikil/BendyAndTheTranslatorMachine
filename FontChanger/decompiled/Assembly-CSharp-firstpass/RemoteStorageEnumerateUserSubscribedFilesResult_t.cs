using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200008C RID: 140
	[CallbackIdentity(1314)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageEnumerateUserSubscribedFilesResult_t
	{
		// Token: 0x0400017D RID: 381
		public const int k_iCallback = 1314;

		// Token: 0x0400017E RID: 382
		public EResult m_eResult;

		// Token: 0x0400017F RID: 383
		public int m_nResultsReturned;

		// Token: 0x04000180 RID: 384
		public int m_nTotalResultCount;

		// Token: 0x04000181 RID: 385
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public PublishedFileId_t[] m_rgPublishedFileId;

		// Token: 0x04000182 RID: 386
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public uint[] m_rgRTimeSubscribed;
	}
}
