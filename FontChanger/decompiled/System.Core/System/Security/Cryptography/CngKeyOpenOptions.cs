using System;

namespace System.Security.Cryptography
{
	// Token: 0x0200004F RID: 79
	[Flags]
	public enum CngKeyOpenOptions
	{
		// Token: 0x04000338 RID: 824
		None = 0,
		// Token: 0x04000339 RID: 825
		UserKey = 0,
		// Token: 0x0400033A RID: 826
		MachineKey = 32,
		// Token: 0x0400033B RID: 827
		Silent = 64
	}
}
