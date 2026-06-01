using System;

namespace System.EnterpriseServices.CompensatingResourceManager
{
	// Token: 0x02000078 RID: 120
	[Serializable]
	public enum TransactionState
	{
		// Token: 0x040000CD RID: 205
		Active,
		// Token: 0x040000CE RID: 206
		Committed,
		// Token: 0x040000CF RID: 207
		Aborted,
		// Token: 0x040000D0 RID: 208
		Indoubt
	}
}
