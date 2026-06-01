using System;

namespace Steamworks
{
	// Token: 0x020000E9 RID: 233
	[Flags]
	public enum ERemoteStoragePlatform
	{
		// Token: 0x040004A6 RID: 1190
		k_ERemoteStoragePlatformNone = 0,
		// Token: 0x040004A7 RID: 1191
		k_ERemoteStoragePlatformWindows = 1,
		// Token: 0x040004A8 RID: 1192
		k_ERemoteStoragePlatformOSX = 2,
		// Token: 0x040004A9 RID: 1193
		k_ERemoteStoragePlatformPS3 = 4,
		// Token: 0x040004AA RID: 1194
		k_ERemoteStoragePlatformLinux = 8,
		// Token: 0x040004AB RID: 1195
		k_ERemoteStoragePlatformReserved2 = 16,
		// Token: 0x040004AC RID: 1196
		k_ERemoteStoragePlatformAll = -1
	}
}
