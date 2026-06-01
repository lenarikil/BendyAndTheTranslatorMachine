using System;

namespace System.Net.Sockets
{
	// Token: 0x020007AD RID: 1965
	public enum ProtocolType
	{
		// Token: 0x04002503 RID: 9475
		IP,
		// Token: 0x04002504 RID: 9476
		IPv6HopByHopOptions = 0,
		// Token: 0x04002505 RID: 9477
		Icmp,
		// Token: 0x04002506 RID: 9478
		Igmp,
		// Token: 0x04002507 RID: 9479
		Ggp,
		// Token: 0x04002508 RID: 9480
		IPv4,
		// Token: 0x04002509 RID: 9481
		Tcp = 6,
		// Token: 0x0400250A RID: 9482
		Pup = 12,
		// Token: 0x0400250B RID: 9483
		Udp = 17,
		// Token: 0x0400250C RID: 9484
		Idp = 22,
		// Token: 0x0400250D RID: 9485
		IPv6 = 41,
		// Token: 0x0400250E RID: 9486
		IPv6RoutingHeader = 43,
		// Token: 0x0400250F RID: 9487
		IPv6FragmentHeader,
		// Token: 0x04002510 RID: 9488
		IPSecEncapsulatingSecurityPayload = 50,
		// Token: 0x04002511 RID: 9489
		IPSecAuthenticationHeader,
		// Token: 0x04002512 RID: 9490
		IcmpV6 = 58,
		// Token: 0x04002513 RID: 9491
		IPv6NoNextHeader,
		// Token: 0x04002514 RID: 9492
		IPv6DestinationOptions,
		// Token: 0x04002515 RID: 9493
		ND = 77,
		// Token: 0x04002516 RID: 9494
		Raw = 255,
		// Token: 0x04002517 RID: 9495
		Unspecified = 0,
		// Token: 0x04002518 RID: 9496
		Ipx = 1000,
		// Token: 0x04002519 RID: 9497
		Spx = 1256,
		// Token: 0x0400251A RID: 9498
		SpxII,
		// Token: 0x0400251B RID: 9499
		Unknown = -1
	}
}
