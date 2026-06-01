using System;

namespace System.EnterpriseServices
{
	// Token: 0x02000052 RID: 82
	[Serializable]
	public enum TransactionIsolationLevel
	{
		// Token: 0x0400009C RID: 156
		Any,
		// Token: 0x0400009D RID: 157
		ReadCommitted = 2,
		// Token: 0x0400009E RID: 158
		ReadUncommitted = 1,
		// Token: 0x0400009F RID: 159
		RepeatableRead = 3,
		// Token: 0x040000A0 RID: 160
		Serializable
	}
}
