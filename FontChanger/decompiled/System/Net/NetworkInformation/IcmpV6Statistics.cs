using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006ED RID: 1773
	public abstract class IcmpV6Statistics
	{
		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06003904 RID: 14596
		public abstract long DestinationUnreachableMessagesReceived { get; }

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06003905 RID: 14597
		public abstract long DestinationUnreachableMessagesSent { get; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06003906 RID: 14598
		public abstract long EchoRepliesReceived { get; }

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06003907 RID: 14599
		public abstract long EchoRepliesSent { get; }

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06003908 RID: 14600
		public abstract long EchoRequestsReceived { get; }

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x06003909 RID: 14601
		public abstract long EchoRequestsSent { get; }

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x0600390A RID: 14602
		public abstract long ErrorsReceived { get; }

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x0600390B RID: 14603
		public abstract long ErrorsSent { get; }

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x0600390C RID: 14604
		public abstract long MembershipQueriesReceived { get; }

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x0600390D RID: 14605
		public abstract long MembershipQueriesSent { get; }

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x0600390E RID: 14606
		public abstract long MembershipReductionsReceived { get; }

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x0600390F RID: 14607
		public abstract long MembershipReductionsSent { get; }

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06003910 RID: 14608
		public abstract long MembershipReportsReceived { get; }

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06003911 RID: 14609
		public abstract long MembershipReportsSent { get; }

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06003912 RID: 14610
		public abstract long MessagesReceived { get; }

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06003913 RID: 14611
		public abstract long MessagesSent { get; }

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06003914 RID: 14612
		public abstract long NeighborAdvertisementsReceived { get; }

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06003915 RID: 14613
		public abstract long NeighborAdvertisementsSent { get; }

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06003916 RID: 14614
		public abstract long NeighborSolicitsReceived { get; }

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06003917 RID: 14615
		public abstract long NeighborSolicitsSent { get; }

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06003918 RID: 14616
		public abstract long PacketTooBigMessagesReceived { get; }

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06003919 RID: 14617
		public abstract long PacketTooBigMessagesSent { get; }

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x0600391A RID: 14618
		public abstract long ParameterProblemsReceived { get; }

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x0600391B RID: 14619
		public abstract long ParameterProblemsSent { get; }

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x0600391C RID: 14620
		public abstract long RedirectsReceived { get; }

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x0600391D RID: 14621
		public abstract long RedirectsSent { get; }

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x0600391E RID: 14622
		public abstract long RouterAdvertisementsReceived { get; }

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x0600391F RID: 14623
		public abstract long RouterAdvertisementsSent { get; }

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06003920 RID: 14624
		public abstract long RouterSolicitsReceived { get; }

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06003921 RID: 14625
		public abstract long RouterSolicitsSent { get; }

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06003922 RID: 14626
		public abstract long TimeExceededMessagesReceived { get; }

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06003923 RID: 14627
		public abstract long TimeExceededMessagesSent { get; }
	}
}
