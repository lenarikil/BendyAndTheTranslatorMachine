using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006E0 RID: 1760
	public abstract class IPAddressInformation
	{
		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06003878 RID: 14456
		public abstract IPAddress Address { get; }

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06003879 RID: 14457
		public abstract bool IsDnsEligible { get; }

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x0600387A RID: 14458
		public abstract bool IsTransient { get; }
	}
}
