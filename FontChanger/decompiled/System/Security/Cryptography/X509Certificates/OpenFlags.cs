using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020002BD RID: 701
	[Flags]
	public enum OpenFlags
	{
		// Token: 0x04000C59 RID: 3161
		ReadOnly = 0,
		// Token: 0x04000C5A RID: 3162
		ReadWrite = 1,
		// Token: 0x04000C5B RID: 3163
		MaxAllowed = 2,
		// Token: 0x04000C5C RID: 3164
		OpenExistingOnly = 4,
		// Token: 0x04000C5D RID: 3165
		IncludeArchived = 8
	}
}
