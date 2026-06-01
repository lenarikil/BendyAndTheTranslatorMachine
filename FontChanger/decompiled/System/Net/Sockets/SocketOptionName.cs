using System;

namespace System.Net.Sockets
{
	// Token: 0x020007B7 RID: 1975
	public enum SocketOptionName
	{
		// Token: 0x0400257D RID: 9597
		Debug = 1,
		// Token: 0x0400257E RID: 9598
		AcceptConnection,
		// Token: 0x0400257F RID: 9599
		ReuseAddress = 4,
		// Token: 0x04002580 RID: 9600
		KeepAlive = 8,
		// Token: 0x04002581 RID: 9601
		DontRoute = 16,
		// Token: 0x04002582 RID: 9602
		Broadcast = 32,
		// Token: 0x04002583 RID: 9603
		UseLoopback = 64,
		// Token: 0x04002584 RID: 9604
		Linger = 128,
		// Token: 0x04002585 RID: 9605
		OutOfBandInline = 256,
		// Token: 0x04002586 RID: 9606
		DontLinger = -129,
		// Token: 0x04002587 RID: 9607
		ExclusiveAddressUse = -5,
		// Token: 0x04002588 RID: 9608
		SendBuffer = 4097,
		// Token: 0x04002589 RID: 9609
		ReceiveBuffer,
		// Token: 0x0400258A RID: 9610
		SendLowWater,
		// Token: 0x0400258B RID: 9611
		ReceiveLowWater,
		// Token: 0x0400258C RID: 9612
		SendTimeout,
		// Token: 0x0400258D RID: 9613
		ReceiveTimeout,
		// Token: 0x0400258E RID: 9614
		Error,
		// Token: 0x0400258F RID: 9615
		Type,
		// Token: 0x04002590 RID: 9616
		ReuseUnicastPort = 12295,
		// Token: 0x04002591 RID: 9617
		MaxConnections = 2147483647,
		// Token: 0x04002592 RID: 9618
		IPOptions = 1,
		// Token: 0x04002593 RID: 9619
		HeaderIncluded,
		// Token: 0x04002594 RID: 9620
		TypeOfService,
		// Token: 0x04002595 RID: 9621
		IpTimeToLive,
		// Token: 0x04002596 RID: 9622
		MulticastInterface = 9,
		// Token: 0x04002597 RID: 9623
		MulticastTimeToLive,
		// Token: 0x04002598 RID: 9624
		MulticastLoopback,
		// Token: 0x04002599 RID: 9625
		AddMembership,
		// Token: 0x0400259A RID: 9626
		DropMembership,
		// Token: 0x0400259B RID: 9627
		DontFragment,
		// Token: 0x0400259C RID: 9628
		AddSourceMembership,
		// Token: 0x0400259D RID: 9629
		DropSourceMembership,
		// Token: 0x0400259E RID: 9630
		BlockSource,
		// Token: 0x0400259F RID: 9631
		UnblockSource,
		// Token: 0x040025A0 RID: 9632
		PacketInformation,
		// Token: 0x040025A1 RID: 9633
		HopLimit = 21,
		// Token: 0x040025A2 RID: 9634
		IPProtectionLevel = 23,
		// Token: 0x040025A3 RID: 9635
		IPv6Only = 27,
		// Token: 0x040025A4 RID: 9636
		NoDelay = 1,
		// Token: 0x040025A5 RID: 9637
		BsdUrgent,
		// Token: 0x040025A6 RID: 9638
		Expedited = 2,
		// Token: 0x040025A7 RID: 9639
		NoChecksum = 1,
		// Token: 0x040025A8 RID: 9640
		ChecksumCoverage = 20,
		// Token: 0x040025A9 RID: 9641
		UpdateAcceptContext = 28683,
		// Token: 0x040025AA RID: 9642
		UpdateConnectContext = 28688
	}
}
