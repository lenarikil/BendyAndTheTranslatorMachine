using System;

namespace System.Data.SqlClient
{
	// Token: 0x02000214 RID: 532
	public enum SqlNotificationSource
	{
		// Token: 0x040010BF RID: 4287
		Data,
		// Token: 0x040010C0 RID: 4288
		Timeout,
		// Token: 0x040010C1 RID: 4289
		Object,
		// Token: 0x040010C2 RID: 4290
		Database,
		// Token: 0x040010C3 RID: 4291
		System,
		// Token: 0x040010C4 RID: 4292
		Statement,
		// Token: 0x040010C5 RID: 4293
		Environment,
		// Token: 0x040010C6 RID: 4294
		Execution,
		// Token: 0x040010C7 RID: 4295
		Owner,
		// Token: 0x040010C8 RID: 4296
		Unknown = -1,
		// Token: 0x040010C9 RID: 4297
		Client = -2
	}
}
