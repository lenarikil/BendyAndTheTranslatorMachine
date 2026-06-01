using System;

namespace System.Data
{
	// Token: 0x0200010A RID: 266
	public enum IsolationLevel
	{
		// Token: 0x0400096D RID: 2413
		Unspecified = -1,
		// Token: 0x0400096E RID: 2414
		Chaos = 16,
		// Token: 0x0400096F RID: 2415
		ReadUncommitted = 256,
		// Token: 0x04000970 RID: 2416
		ReadCommitted = 4096,
		// Token: 0x04000971 RID: 2417
		RepeatableRead = 65536,
		// Token: 0x04000972 RID: 2418
		Serializable = 1048576,
		// Token: 0x04000973 RID: 2419
		Snapshot = 16777216
	}
}
