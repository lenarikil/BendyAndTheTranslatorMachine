using System;

namespace System.Security.Cryptography
{
	// Token: 0x02000051 RID: 81
	[Flags]
	public enum CngKeyUsages
	{
		// Token: 0x04000340 RID: 832
		None = 0,
		// Token: 0x04000341 RID: 833
		Decryption = 1,
		// Token: 0x04000342 RID: 834
		Signing = 2,
		// Token: 0x04000343 RID: 835
		KeyAgreement = 4,
		// Token: 0x04000344 RID: 836
		AllUsages = 16777215
	}
}
