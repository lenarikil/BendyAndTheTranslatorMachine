using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006EE RID: 1774
	public abstract class MulticastIPAddressInformation : IPAddressInformation
	{
		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06003925 RID: 14629
		public abstract long AddressPreferredLifetime { get; }

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06003926 RID: 14630
		public abstract long AddressValidLifetime { get; }

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06003927 RID: 14631
		public abstract long DhcpLeaseLifetime { get; }

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06003928 RID: 14632
		public abstract DuplicateAddressDetectionState DuplicateAddressDetectionState { get; }

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06003929 RID: 14633
		public abstract PrefixOrigin PrefixOrigin { get; }

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x0600392A RID: 14634
		public abstract SuffixOrigin SuffixOrigin { get; }
	}
}
