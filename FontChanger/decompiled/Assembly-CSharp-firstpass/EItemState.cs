using System;

namespace Steamworks
{
	// Token: 0x020000F7 RID: 247
	[Flags]
	public enum EItemState
	{
		// Token: 0x0400051F RID: 1311
		k_EItemStateNone = 0,
		// Token: 0x04000520 RID: 1312
		k_EItemStateSubscribed = 1,
		// Token: 0x04000521 RID: 1313
		k_EItemStateLegacyItem = 2,
		// Token: 0x04000522 RID: 1314
		k_EItemStateInstalled = 4,
		// Token: 0x04000523 RID: 1315
		k_EItemStateNeedsUpdate = 8,
		// Token: 0x04000524 RID: 1316
		k_EItemStateDownloading = 16,
		// Token: 0x04000525 RID: 1317
		k_EItemStateDownloadPending = 32
	}
}
