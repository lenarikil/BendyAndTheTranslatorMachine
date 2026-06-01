using System;

namespace System.Security.Cryptography
{
	// Token: 0x0200004D RID: 77
	[Flags]
	public enum CngExportPolicies
	{
		// Token: 0x0400032E RID: 814
		None = 0,
		// Token: 0x0400032F RID: 815
		AllowExport = 1,
		// Token: 0x04000330 RID: 816
		AllowPlaintextExport = 2,
		// Token: 0x04000331 RID: 817
		AllowArchiving = 4,
		// Token: 0x04000332 RID: 818
		AllowPlaintextArchiving = 8
	}
}
