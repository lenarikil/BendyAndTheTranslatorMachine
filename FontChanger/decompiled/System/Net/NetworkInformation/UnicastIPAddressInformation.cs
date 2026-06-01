using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000709 RID: 1801
	public abstract class UnicastIPAddressInformation : IPAddressInformation
	{
		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060039B1 RID: 14769
		public abstract long AddressPreferredLifetime { get; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060039B2 RID: 14770
		public abstract long AddressValidLifetime { get; }

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060039B3 RID: 14771
		public abstract long DhcpLeaseLifetime { get; }

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x060039B4 RID: 14772
		public abstract DuplicateAddressDetectionState DuplicateAddressDetectionState { get; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x060039B5 RID: 14773
		public abstract PrefixOrigin PrefixOrigin { get; }

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x060039B6 RID: 14774
		public abstract SuffixOrigin SuffixOrigin { get; }

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x060039B7 RID: 14775
		public abstract IPAddress IPv4Mask { get; }

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x060039B8 RID: 14776 RVA: 0x0000829A File Offset: 0x0000649A
		public virtual int PrefixLength
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}
}
