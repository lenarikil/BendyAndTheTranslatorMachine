using System;

namespace System.Data.SqlTypes
{
	// Token: 0x02000316 RID: 790
	[Flags]
	public enum SqlCompareOptions
	{
		// Token: 0x040018DB RID: 6363
		None = 0,
		// Token: 0x040018DC RID: 6364
		IgnoreCase = 1,
		// Token: 0x040018DD RID: 6365
		IgnoreNonSpace = 2,
		// Token: 0x040018DE RID: 6366
		IgnoreKanaType = 8,
		// Token: 0x040018DF RID: 6367
		IgnoreWidth = 16,
		// Token: 0x040018E0 RID: 6368
		BinarySort = 32768,
		// Token: 0x040018E1 RID: 6369
		BinarySort2 = 16384
	}
}
