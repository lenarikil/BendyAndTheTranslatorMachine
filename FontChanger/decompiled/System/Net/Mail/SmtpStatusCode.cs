using System;

namespace System.Net.Mail
{
	// Token: 0x02000813 RID: 2067
	public enum SmtpStatusCode
	{
		// Token: 0x04002786 RID: 10118
		BadCommandSequence = 503,
		// Token: 0x04002787 RID: 10119
		CannotVerifyUserWillAttemptDelivery = 252,
		// Token: 0x04002788 RID: 10120
		ClientNotPermitted = 454,
		// Token: 0x04002789 RID: 10121
		CommandNotImplemented = 502,
		// Token: 0x0400278A RID: 10122
		CommandParameterNotImplemented = 504,
		// Token: 0x0400278B RID: 10123
		CommandUnrecognized = 500,
		// Token: 0x0400278C RID: 10124
		ExceededStorageAllocation = 552,
		// Token: 0x0400278D RID: 10125
		GeneralFailure = -1,
		// Token: 0x0400278E RID: 10126
		HelpMessage = 214,
		// Token: 0x0400278F RID: 10127
		InsufficientStorage = 452,
		// Token: 0x04002790 RID: 10128
		LocalErrorInProcessing = 451,
		// Token: 0x04002791 RID: 10129
		MailboxBusy = 450,
		// Token: 0x04002792 RID: 10130
		MailboxNameNotAllowed = 553,
		// Token: 0x04002793 RID: 10131
		MailboxUnavailable = 550,
		// Token: 0x04002794 RID: 10132
		Ok = 250,
		// Token: 0x04002795 RID: 10133
		ServiceClosingTransmissionChannel = 221,
		// Token: 0x04002796 RID: 10134
		ServiceNotAvailable = 421,
		// Token: 0x04002797 RID: 10135
		ServiceReady = 220,
		// Token: 0x04002798 RID: 10136
		StartMailInput = 354,
		// Token: 0x04002799 RID: 10137
		SyntaxError = 501,
		// Token: 0x0400279A RID: 10138
		SystemStatus = 211,
		// Token: 0x0400279B RID: 10139
		TransactionFailed = 554,
		// Token: 0x0400279C RID: 10140
		UserNotLocalTryAlternatePath = 551,
		// Token: 0x0400279D RID: 10141
		UserNotLocalWillForward = 251,
		// Token: 0x0400279E RID: 10142
		MustIssueStartTlsFirst = 530
	}
}
