using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006FF RID: 1791
	public enum ScopeLevel
	{
		// Token: 0x040021B7 RID: 8631
		None,
		// Token: 0x040021B8 RID: 8632
		Interface,
		// Token: 0x040021B9 RID: 8633
		Link,
		// Token: 0x040021BA RID: 8634
		Subnet,
		// Token: 0x040021BB RID: 8635
		Admin,
		// Token: 0x040021BC RID: 8636
		Site,
		// Token: 0x040021BD RID: 8637
		Organization = 8,
		// Token: 0x040021BE RID: 8638
		Global = 14
	}
}
