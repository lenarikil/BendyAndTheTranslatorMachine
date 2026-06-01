using System;

namespace System.Security.Cryptography
{
	// Token: 0x02000053 RID: 83
	[Flags]
	public enum CngUIProtectionLevels
	{
		// Token: 0x0400034A RID: 842
		None = 0,
		// Token: 0x0400034B RID: 843
		ProtectKey = 1,
		// Token: 0x0400034C RID: 844
		ForceHighProtection = 2
	}
}
