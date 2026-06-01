using System;

namespace System.Data
{
	// Token: 0x020000C6 RID: 198
	[Flags]
	public enum DataRowState
	{
		// Token: 0x040007E9 RID: 2025
		Detached = 1,
		// Token: 0x040007EA RID: 2026
		Unchanged = 2,
		// Token: 0x040007EB RID: 2027
		Added = 4,
		// Token: 0x040007EC RID: 2028
		Deleted = 8,
		// Token: 0x040007ED RID: 2029
		Modified = 16
	}
}
