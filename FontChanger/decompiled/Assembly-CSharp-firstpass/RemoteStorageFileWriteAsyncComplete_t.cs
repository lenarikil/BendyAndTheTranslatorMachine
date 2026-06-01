using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200009D RID: 157
	[CallbackIdentity(1331)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct RemoteStorageFileWriteAsyncComplete_t
	{
		// Token: 0x040001DD RID: 477
		public const int k_iCallback = 1331;

		// Token: 0x040001DE RID: 478
		public EResult m_eResult;
	}
}
