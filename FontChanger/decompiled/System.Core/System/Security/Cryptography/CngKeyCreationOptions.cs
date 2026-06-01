using System;

namespace System.Security.Cryptography
{
	// Token: 0x0200004E RID: 78
	[Flags]
	public enum CngKeyCreationOptions
	{
		// Token: 0x04000334 RID: 820
		None = 0,
		// Token: 0x04000335 RID: 821
		MachineKey = 32,
		// Token: 0x04000336 RID: 822
		OverwriteExistingKey = 128
	}
}
