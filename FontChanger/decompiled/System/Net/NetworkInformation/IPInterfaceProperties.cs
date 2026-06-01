using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006E4 RID: 1764
	public abstract class IPInterfaceProperties
	{
		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060038B6 RID: 14518
		public abstract bool IsDnsEnabled { get; }

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060038B7 RID: 14519
		public abstract string DnsSuffix { get; }

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060038B8 RID: 14520
		public abstract bool IsDynamicDnsEnabled { get; }

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060038B9 RID: 14521
		public abstract UnicastIPAddressInformationCollection UnicastAddresses { get; }

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060038BA RID: 14522
		public abstract MulticastIPAddressInformationCollection MulticastAddresses { get; }

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060038BB RID: 14523
		public abstract IPAddressInformationCollection AnycastAddresses { get; }

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060038BC RID: 14524
		public abstract IPAddressCollection DnsAddresses { get; }

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x060038BD RID: 14525
		public abstract GatewayIPAddressInformationCollection GatewayAddresses { get; }

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x060038BE RID: 14526
		public abstract IPAddressCollection DhcpServerAddresses { get; }

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x060038BF RID: 14527
		public abstract IPAddressCollection WinsServersAddresses { get; }

		// Token: 0x060038C0 RID: 14528
		public abstract IPv4InterfaceProperties GetIPv4Properties();

		// Token: 0x060038C1 RID: 14529
		public abstract IPv6InterfaceProperties GetIPv6Properties();
	}
}
