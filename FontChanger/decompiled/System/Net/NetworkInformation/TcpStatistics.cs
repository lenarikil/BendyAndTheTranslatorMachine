using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000707 RID: 1799
	public abstract class TcpStatistics
	{
		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x0600399C RID: 14748
		public abstract long ConnectionsAccepted { get; }

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x0600399D RID: 14749
		public abstract long ConnectionsInitiated { get; }

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x0600399E RID: 14750
		public abstract long CumulativeConnections { get; }

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x0600399F RID: 14751
		public abstract long CurrentConnections { get; }

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x060039A0 RID: 14752
		public abstract long ErrorsReceived { get; }

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x060039A1 RID: 14753
		public abstract long FailedConnectionAttempts { get; }

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x060039A2 RID: 14754
		public abstract long MaximumConnections { get; }

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x060039A3 RID: 14755
		public abstract long MaximumTransmissionTimeout { get; }

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x060039A4 RID: 14756
		public abstract long MinimumTransmissionTimeout { get; }

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x060039A5 RID: 14757
		public abstract long ResetConnections { get; }

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x060039A6 RID: 14758
		public abstract long SegmentsReceived { get; }

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x060039A7 RID: 14759
		public abstract long SegmentsResent { get; }

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x060039A8 RID: 14760
		public abstract long SegmentsSent { get; }

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x060039A9 RID: 14761
		public abstract long ResetsSent { get; }
	}
}
