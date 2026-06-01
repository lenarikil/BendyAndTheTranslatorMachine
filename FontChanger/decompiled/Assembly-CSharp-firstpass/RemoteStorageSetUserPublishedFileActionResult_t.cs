using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000099 RID: 153
	[CallbackIdentity(1327)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageSetUserPublishedFileActionResult_t
	{
		// Token: 0x040001CB RID: 459
		public const int k_iCallback = 1327;

		// Token: 0x040001CC RID: 460
		public EResult m_eResult;

		// Token: 0x040001CD RID: 461
		public PublishedFileId_t m_nPublishedFileId;

		// Token: 0x040001CE RID: 462
		public EWorkshopFileAction m_eAction;
	}
}
