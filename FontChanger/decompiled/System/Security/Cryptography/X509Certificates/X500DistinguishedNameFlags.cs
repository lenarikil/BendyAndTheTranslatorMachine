using System;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x020002C1 RID: 705
	[Flags]
	public enum X500DistinguishedNameFlags
	{
		// Token: 0x04000C6D RID: 3181
		None = 0,
		// Token: 0x04000C6E RID: 3182
		Reversed = 1,
		// Token: 0x04000C6F RID: 3183
		UseSemicolons = 16,
		// Token: 0x04000C70 RID: 3184
		DoNotUsePlusSign = 32,
		// Token: 0x04000C71 RID: 3185
		DoNotUseQuotes = 64,
		// Token: 0x04000C72 RID: 3186
		UseCommas = 128,
		// Token: 0x04000C73 RID: 3187
		UseNewLines = 256,
		// Token: 0x04000C74 RID: 3188
		UseUTF8Encoding = 4096,
		// Token: 0x04000C75 RID: 3189
		UseT61Encoding = 8192,
		// Token: 0x04000C76 RID: 3190
		ForceUTF8Encoding = 16384
	}
}
