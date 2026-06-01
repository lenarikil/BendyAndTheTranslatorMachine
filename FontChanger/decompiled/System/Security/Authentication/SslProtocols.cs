using System;

namespace System.Security.Authentication
{
	// Token: 0x020002A0 RID: 672
	[Flags]
	public enum SslProtocols
	{
		// Token: 0x04000BE8 RID: 3048
		None = 0,
		// Token: 0x04000BE9 RID: 3049
		Ssl2 = 12,
		// Token: 0x04000BEA RID: 3050
		Ssl3 = 48,
		// Token: 0x04000BEB RID: 3051
		Tls = 192,
		// Token: 0x04000BEC RID: 3052
		[MonoTODO("unsupported")]
		Tls11 = 768,
		// Token: 0x04000BED RID: 3053
		[MonoTODO("unsupported")]
		Tls12 = 3072,
		// Token: 0x04000BEE RID: 3054
		Tls13 = 12288,
		// Token: 0x04000BEF RID: 3055
		Default = 240
	}
}
