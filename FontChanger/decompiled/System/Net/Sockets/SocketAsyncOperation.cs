using System;

namespace System.Net.Sockets
{
	// Token: 0x020007AF RID: 1967
	public enum SocketAsyncOperation
	{
		// Token: 0x04002521 RID: 9505
		None,
		// Token: 0x04002522 RID: 9506
		Accept,
		// Token: 0x04002523 RID: 9507
		Connect,
		// Token: 0x04002524 RID: 9508
		Disconnect,
		// Token: 0x04002525 RID: 9509
		Receive,
		// Token: 0x04002526 RID: 9510
		ReceiveFrom,
		// Token: 0x04002527 RID: 9511
		ReceiveMessageFrom,
		// Token: 0x04002528 RID: 9512
		Send,
		// Token: 0x04002529 RID: 9513
		SendPackets,
		// Token: 0x0400252A RID: 9514
		SendTo
	}
}
