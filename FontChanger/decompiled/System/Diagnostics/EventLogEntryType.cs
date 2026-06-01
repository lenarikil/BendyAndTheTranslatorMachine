using System;

namespace System.Diagnostics
{
	// Token: 0x0200025D RID: 605
	public enum EventLogEntryType
	{
		// Token: 0x04000AC9 RID: 2761
		Error = 1,
		// Token: 0x04000ACA RID: 2762
		Warning,
		// Token: 0x04000ACB RID: 2763
		Information = 4,
		// Token: 0x04000ACC RID: 2764
		SuccessAudit = 8,
		// Token: 0x04000ACD RID: 2765
		FailureAudit = 16
	}
}
