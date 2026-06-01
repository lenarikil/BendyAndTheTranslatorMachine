using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x020000CC RID: 204
	[CallbackIdentity(4605)]
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct BroadcastUploadStop_t
	{
		// Token: 0x04000272 RID: 626
		public const int k_iCallback = 4605;

		// Token: 0x04000273 RID: 627
		public EBroadcastUploadResult m_eResult;
	}
}
