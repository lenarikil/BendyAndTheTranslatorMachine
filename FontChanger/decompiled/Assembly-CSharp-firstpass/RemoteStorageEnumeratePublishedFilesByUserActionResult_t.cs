using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009A RID: 154
	[CallbackIdentity(1328)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageEnumeratePublishedFilesByUserActionResult_t
	{
		// Token: 0x040001CF RID: 463
		public const int k_iCallback = 1328;

		// Token: 0x040001D0 RID: 464
		public EResult m_eResult;

		// Token: 0x040001D1 RID: 465
		public EWorkshopFileAction m_eAction;

		// Token: 0x040001D2 RID: 466
		public int m_nResultsReturned;

		// Token: 0x040001D3 RID: 467
		public int m_nTotalResultCount;

		// Token: 0x040001D4 RID: 468
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public PublishedFileId_t[] m_rgPublishedFileId;

		// Token: 0x040001D5 RID: 469
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 50)]
		public uint[] m_rgRTimeUpdated;
	}
}
