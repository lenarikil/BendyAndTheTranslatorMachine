using System;

namespace System.Security.Authentication
{
	// Token: 0x0200029C RID: 668
	public enum CipherAlgorithmType
	{
		// Token: 0x04000BD1 RID: 3025
		None,
		// Token: 0x04000BD2 RID: 3026
		Null = 24576,
		// Token: 0x04000BD3 RID: 3027
		Aes = 26129,
		// Token: 0x04000BD4 RID: 3028
		Aes128 = 26126,
		// Token: 0x04000BD5 RID: 3029
		Aes192,
		// Token: 0x04000BD6 RID: 3030
		Aes256,
		// Token: 0x04000BD7 RID: 3031
		Des = 26113,
		// Token: 0x04000BD8 RID: 3032
		Rc2,
		// Token: 0x04000BD9 RID: 3033
		Rc4 = 26625,
		// Token: 0x04000BDA RID: 3034
		TripleDes = 26115
	}
}
