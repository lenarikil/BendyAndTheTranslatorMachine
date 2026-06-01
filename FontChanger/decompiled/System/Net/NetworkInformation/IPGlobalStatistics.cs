using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006E3 RID: 1763
	public abstract class IPGlobalStatistics
	{
		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x0600389F RID: 14495
		public abstract int DefaultTtl { get; }

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x060038A0 RID: 14496
		public abstract bool ForwardingEnabled { get; }

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x060038A1 RID: 14497
		public abstract int NumberOfInterfaces { get; }

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x060038A2 RID: 14498
		public abstract int NumberOfIPAddresses { get; }

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x060038A3 RID: 14499
		public abstract long OutputPacketRequests { get; }

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x060038A4 RID: 14500
		public abstract long OutputPacketRoutingDiscards { get; }

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x060038A5 RID: 14501
		public abstract long OutputPacketsDiscarded { get; }

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x060038A6 RID: 14502
		public abstract long OutputPacketsWithNoRoute { get; }

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x060038A7 RID: 14503
		public abstract long PacketFragmentFailures { get; }

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x060038A8 RID: 14504
		public abstract long PacketReassembliesRequired { get; }

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060038A9 RID: 14505
		public abstract long PacketReassemblyFailures { get; }

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060038AA RID: 14506
		public abstract long PacketReassemblyTimeout { get; }

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060038AB RID: 14507
		public abstract long PacketsFragmented { get; }

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060038AC RID: 14508
		public abstract long PacketsReassembled { get; }

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060038AD RID: 14509
		public abstract long ReceivedPackets { get; }

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x060038AE RID: 14510
		public abstract long ReceivedPacketsDelivered { get; }

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060038AF RID: 14511
		public abstract long ReceivedPacketsDiscarded { get; }

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060038B0 RID: 14512
		public abstract long ReceivedPacketsForwarded { get; }

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060038B1 RID: 14513
		public abstract long ReceivedPacketsWithAddressErrors { get; }

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060038B2 RID: 14514
		public abstract long ReceivedPacketsWithHeadersErrors { get; }

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060038B3 RID: 14515
		public abstract long ReceivedPacketsWithUnknownProtocol { get; }

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060038B4 RID: 14516
		public abstract int NumberOfRoutes { get; }
	}
}
