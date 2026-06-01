using System;

namespace System.Diagnostics
{
	// Token: 0x02000281 RID: 641
	public enum ThreadPriorityLevel
	{
		// Token: 0x04000B68 RID: 2920
		AboveNormal = 1,
		// Token: 0x04000B69 RID: 2921
		BelowNormal = -1,
		// Token: 0x04000B6A RID: 2922
		Highest = 2,
		// Token: 0x04000B6B RID: 2923
		Idle = -15,
		// Token: 0x04000B6C RID: 2924
		Lowest = -2,
		// Token: 0x04000B6D RID: 2925
		Normal = 0,
		// Token: 0x04000B6E RID: 2926
		TimeCritical = 15
	}
}
