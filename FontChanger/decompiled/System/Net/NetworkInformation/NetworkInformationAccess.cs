using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006F5 RID: 1781
	[Flags]
	public enum NetworkInformationAccess
	{
		// Token: 0x04002192 RID: 8594
		None = 0,
		// Token: 0x04002193 RID: 8595
		Read = 1,
		// Token: 0x04002194 RID: 8596
		Ping = 4
	}
}
