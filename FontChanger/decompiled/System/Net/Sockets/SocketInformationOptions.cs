using System;

namespace System.Net.Sockets
{
	// Token: 0x020007B5 RID: 1973
	[Flags]
	public enum SocketInformationOptions
	{
		// Token: 0x04002572 RID: 9586
		NonBlocking = 1,
		// Token: 0x04002573 RID: 9587
		Connected = 2,
		// Token: 0x04002574 RID: 9588
		Listening = 4,
		// Token: 0x04002575 RID: 9589
		UseOnlyOverlappedIO = 8
	}
}
