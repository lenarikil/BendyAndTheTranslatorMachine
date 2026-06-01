using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000708 RID: 1800
	public abstract class UdpStatistics
	{
		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x060039AB RID: 14763
		public abstract long DatagramsReceived { get; }

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x060039AC RID: 14764
		public abstract long DatagramsSent { get; }

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x060039AD RID: 14765
		public abstract long IncomingDatagramsDiscarded { get; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060039AE RID: 14766
		public abstract long IncomingDatagramsWithErrors { get; }

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060039AF RID: 14767
		public abstract int UdpListeners { get; }
	}
}
