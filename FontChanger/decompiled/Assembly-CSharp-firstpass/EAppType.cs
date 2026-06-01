using System;

namespace Steamworks
{
	// Token: 0x0200010E RID: 270
	[Flags]
	public enum EAppType
	{
		// Token: 0x0400062D RID: 1581
		k_EAppType_Invalid = 0,
		// Token: 0x0400062E RID: 1582
		k_EAppType_Game = 1,
		// Token: 0x0400062F RID: 1583
		k_EAppType_Application = 2,
		// Token: 0x04000630 RID: 1584
		k_EAppType_Tool = 4,
		// Token: 0x04000631 RID: 1585
		k_EAppType_Demo = 8,
		// Token: 0x04000632 RID: 1586
		k_EAppType_Media_DEPRECATED = 16,
		// Token: 0x04000633 RID: 1587
		k_EAppType_DLC = 32,
		// Token: 0x04000634 RID: 1588
		k_EAppType_Guide = 64,
		// Token: 0x04000635 RID: 1589
		k_EAppType_Driver = 128,
		// Token: 0x04000636 RID: 1590
		k_EAppType_Config = 256,
		// Token: 0x04000637 RID: 1591
		k_EAppType_Hardware = 512,
		// Token: 0x04000638 RID: 1592
		k_EAppType_Franchise = 1024,
		// Token: 0x04000639 RID: 1593
		k_EAppType_Video = 2048,
		// Token: 0x0400063A RID: 1594
		k_EAppType_Plugin = 4096,
		// Token: 0x0400063B RID: 1595
		k_EAppType_Music = 8192,
		// Token: 0x0400063C RID: 1596
		k_EAppType_Series = 16384,
		// Token: 0x0400063D RID: 1597
		k_EAppType_Shortcut = 1073741824,
		// Token: 0x0400063E RID: 1598
		k_EAppType_DepotOnly = -2147483647
	}
}
