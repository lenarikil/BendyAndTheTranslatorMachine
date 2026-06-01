using System;

namespace System.Net
{
	// Token: 0x02000596 RID: 1430
	[Flags]
	public enum SecurityProtocolType
	{
		// Token: 0x040019A7 RID: 6567
		SystemDefault = 0,
		// Token: 0x040019A8 RID: 6568
		Ssl3 = 48,
		// Token: 0x040019A9 RID: 6569
		Tls = 192,
		// Token: 0x040019AA RID: 6570
		Tls11 = 768,
		// Token: 0x040019AB RID: 6571
		Tls12 = 3072,
		// Token: 0x040019AC RID: 6572
		Tls13 = 12288
	}
}
