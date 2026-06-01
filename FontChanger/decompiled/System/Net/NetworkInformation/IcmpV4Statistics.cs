using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006EC RID: 1772
	public abstract class IcmpV4Statistics
	{
		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x060038E9 RID: 14569
		public abstract long AddressMaskRepliesReceived { get; }

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x060038EA RID: 14570
		public abstract long AddressMaskRepliesSent { get; }

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x060038EB RID: 14571
		public abstract long AddressMaskRequestsReceived { get; }

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x060038EC RID: 14572
		public abstract long AddressMaskRequestsSent { get; }

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x060038ED RID: 14573
		public abstract long DestinationUnreachableMessagesReceived { get; }

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x060038EE RID: 14574
		public abstract long DestinationUnreachableMessagesSent { get; }

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x060038EF RID: 14575
		public abstract long EchoRepliesReceived { get; }

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x060038F0 RID: 14576
		public abstract long EchoRepliesSent { get; }

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x060038F1 RID: 14577
		public abstract long EchoRequestsReceived { get; }

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x060038F2 RID: 14578
		public abstract long EchoRequestsSent { get; }

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x060038F3 RID: 14579
		public abstract long ErrorsReceived { get; }

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x060038F4 RID: 14580
		public abstract long ErrorsSent { get; }

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x060038F5 RID: 14581
		public abstract long MessagesReceived { get; }

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x060038F6 RID: 14582
		public abstract long MessagesSent { get; }

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x060038F7 RID: 14583
		public abstract long ParameterProblemsReceived { get; }

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x060038F8 RID: 14584
		public abstract long ParameterProblemsSent { get; }

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x060038F9 RID: 14585
		public abstract long RedirectsReceived { get; }

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x060038FA RID: 14586
		public abstract long RedirectsSent { get; }

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x060038FB RID: 14587
		public abstract long SourceQuenchesReceived { get; }

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x060038FC RID: 14588
		public abstract long SourceQuenchesSent { get; }

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x060038FD RID: 14589
		public abstract long TimeExceededMessagesReceived { get; }

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x060038FE RID: 14590
		public abstract long TimeExceededMessagesSent { get; }

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x060038FF RID: 14591
		public abstract long TimestampRepliesReceived { get; }

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06003900 RID: 14592
		public abstract long TimestampRepliesSent { get; }

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06003901 RID: 14593
		public abstract long TimestampRequestsReceived { get; }

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06003902 RID: 14594
		public abstract long TimestampRequestsSent { get; }
	}
}
