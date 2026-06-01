using System;

namespace System.Net.Sockets
{
	// Token: 0x020007B2 RID: 1970
	public enum SocketError
	{
		// Token: 0x04002534 RID: 9524
		Success,
		// Token: 0x04002535 RID: 9525
		SocketError = -1,
		// Token: 0x04002536 RID: 9526
		Interrupted = 10004,
		// Token: 0x04002537 RID: 9527
		AccessDenied = 10013,
		// Token: 0x04002538 RID: 9528
		Fault,
		// Token: 0x04002539 RID: 9529
		InvalidArgument = 10022,
		// Token: 0x0400253A RID: 9530
		TooManyOpenSockets = 10024,
		// Token: 0x0400253B RID: 9531
		WouldBlock = 10035,
		// Token: 0x0400253C RID: 9532
		InProgress,
		// Token: 0x0400253D RID: 9533
		AlreadyInProgress,
		// Token: 0x0400253E RID: 9534
		NotSocket,
		// Token: 0x0400253F RID: 9535
		DestinationAddressRequired,
		// Token: 0x04002540 RID: 9536
		MessageSize,
		// Token: 0x04002541 RID: 9537
		ProtocolType,
		// Token: 0x04002542 RID: 9538
		ProtocolOption,
		// Token: 0x04002543 RID: 9539
		ProtocolNotSupported,
		// Token: 0x04002544 RID: 9540
		SocketNotSupported,
		// Token: 0x04002545 RID: 9541
		OperationNotSupported,
		// Token: 0x04002546 RID: 9542
		ProtocolFamilyNotSupported,
		// Token: 0x04002547 RID: 9543
		AddressFamilyNotSupported,
		// Token: 0x04002548 RID: 9544
		AddressAlreadyInUse,
		// Token: 0x04002549 RID: 9545
		AddressNotAvailable,
		// Token: 0x0400254A RID: 9546
		NetworkDown,
		// Token: 0x0400254B RID: 9547
		NetworkUnreachable,
		// Token: 0x0400254C RID: 9548
		NetworkReset,
		// Token: 0x0400254D RID: 9549
		ConnectionAborted,
		// Token: 0x0400254E RID: 9550
		ConnectionReset,
		// Token: 0x0400254F RID: 9551
		NoBufferSpaceAvailable,
		// Token: 0x04002550 RID: 9552
		IsConnected,
		// Token: 0x04002551 RID: 9553
		NotConnected,
		// Token: 0x04002552 RID: 9554
		Shutdown,
		// Token: 0x04002553 RID: 9555
		TimedOut = 10060,
		// Token: 0x04002554 RID: 9556
		ConnectionRefused,
		// Token: 0x04002555 RID: 9557
		HostDown = 10064,
		// Token: 0x04002556 RID: 9558
		HostUnreachable,
		// Token: 0x04002557 RID: 9559
		ProcessLimit = 10067,
		// Token: 0x04002558 RID: 9560
		SystemNotReady = 10091,
		// Token: 0x04002559 RID: 9561
		VersionNotSupported,
		// Token: 0x0400255A RID: 9562
		NotInitialized,
		// Token: 0x0400255B RID: 9563
		Disconnecting = 10101,
		// Token: 0x0400255C RID: 9564
		TypeNotFound = 10109,
		// Token: 0x0400255D RID: 9565
		HostNotFound = 11001,
		// Token: 0x0400255E RID: 9566
		TryAgain,
		// Token: 0x0400255F RID: 9567
		NoRecovery,
		// Token: 0x04002560 RID: 9568
		NoData,
		// Token: 0x04002561 RID: 9569
		IOPending = 997,
		// Token: 0x04002562 RID: 9570
		OperationAborted = 995
	}
}
