using System;

namespace Steamworks
{
	// Token: 0x02000113 RID: 275
	[Flags]
	public enum EMarketingMessageFlags
	{
		// Token: 0x04000666 RID: 1638
		k_EMarketingMessageFlagsNone = 0,
		// Token: 0x04000667 RID: 1639
		k_EMarketingMessageFlagsHighPriority = 1,
		// Token: 0x04000668 RID: 1640
		k_EMarketingMessageFlagsPlatformWindows = 2,
		// Token: 0x04000669 RID: 1641
		k_EMarketingMessageFlagsPlatformMac = 4,
		// Token: 0x0400066A RID: 1642
		k_EMarketingMessageFlagsPlatformLinux = 8,
		// Token: 0x0400066B RID: 1643
		k_EMarketingMessageFlagsPlatformRestrictions = 14
	}
}
