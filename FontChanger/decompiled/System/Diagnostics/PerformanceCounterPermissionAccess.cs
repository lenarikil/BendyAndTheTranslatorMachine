using System;

namespace System.Diagnostics
{
	// Token: 0x02000277 RID: 631
	[Flags]
	public enum PerformanceCounterPermissionAccess
	{
		// Token: 0x04000B25 RID: 2853
		None = 0,
		// Token: 0x04000B26 RID: 2854
		[Obsolete]
		Browse = 1,
		// Token: 0x04000B27 RID: 2855
		Read = 1,
		// Token: 0x04000B28 RID: 2856
		Write = 2,
		// Token: 0x04000B29 RID: 2857
		[Obsolete]
		Instrument = 3,
		// Token: 0x04000B2A RID: 2858
		Administer = 7
	}
}
