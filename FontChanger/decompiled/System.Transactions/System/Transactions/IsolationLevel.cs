using System;

namespace System.Transactions
{
	// Token: 0x02000019 RID: 25
	public enum IsolationLevel
	{
		// Token: 0x0400003C RID: 60
		Serializable,
		// Token: 0x0400003D RID: 61
		RepeatableRead,
		// Token: 0x0400003E RID: 62
		ReadCommitted,
		// Token: 0x0400003F RID: 63
		ReadUncommitted,
		// Token: 0x04000040 RID: 64
		Snapshot,
		// Token: 0x04000041 RID: 65
		Chaos,
		// Token: 0x04000042 RID: 66
		Unspecified
	}
}
