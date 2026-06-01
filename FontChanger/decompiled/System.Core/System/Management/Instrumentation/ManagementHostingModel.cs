using System;

namespace System.Management.Instrumentation
{
	// Token: 0x02000382 RID: 898
	public enum ManagementHostingModel
	{
		// Token: 0x04000D08 RID: 3336
		Decoupled,
		// Token: 0x04000D09 RID: 3337
		LocalService = 2,
		// Token: 0x04000D0A RID: 3338
		LocalSystem,
		// Token: 0x04000D0B RID: 3339
		NetworkService = 1
	}
}
