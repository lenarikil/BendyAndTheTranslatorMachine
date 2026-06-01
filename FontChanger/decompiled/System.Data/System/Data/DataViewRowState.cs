using System;

namespace System.Data
{
	// Token: 0x020000DB RID: 219
	[Flags]
	public enum DataViewRowState
	{
		// Token: 0x0400084D RID: 2125
		None = 0,
		// Token: 0x0400084E RID: 2126
		Unchanged = 2,
		// Token: 0x0400084F RID: 2127
		Added = 4,
		// Token: 0x04000850 RID: 2128
		Deleted = 8,
		// Token: 0x04000851 RID: 2129
		ModifiedCurrent = 16,
		// Token: 0x04000852 RID: 2130
		ModifiedOriginal = 32,
		// Token: 0x04000853 RID: 2131
		OriginalRows = 42,
		// Token: 0x04000854 RID: 2132
		CurrentRows = 22
	}
}
