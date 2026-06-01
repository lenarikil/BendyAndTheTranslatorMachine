using System;

namespace System.Net.Sockets
{
	// Token: 0x020007B3 RID: 1971
	[Flags]
	public enum SocketFlags
	{
		// Token: 0x04002564 RID: 9572
		None = 0,
		// Token: 0x04002565 RID: 9573
		OutOfBand = 1,
		// Token: 0x04002566 RID: 9574
		Peek = 2,
		// Token: 0x04002567 RID: 9575
		DontRoute = 4,
		// Token: 0x04002568 RID: 9576
		MaxIOVectorLength = 16,
		// Token: 0x04002569 RID: 9577
		Truncated = 256,
		// Token: 0x0400256A RID: 9578
		ControlDataTruncated = 512,
		// Token: 0x0400256B RID: 9579
		Broadcast = 1024,
		// Token: 0x0400256C RID: 9580
		Multicast = 2048,
		// Token: 0x0400256D RID: 9581
		Partial = 32768
	}
}
