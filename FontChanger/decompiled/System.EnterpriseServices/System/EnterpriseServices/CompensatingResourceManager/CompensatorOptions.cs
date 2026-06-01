using System;

namespace System.EnterpriseServices.CompensatingResourceManager
{
	// Token: 0x02000074 RID: 116
	[Flags]
	[Serializable]
	public enum CompensatorOptions
	{
		// Token: 0x040000B9 RID: 185
		PreparePhase = 1,
		// Token: 0x040000BA RID: 186
		CommitPhase = 2,
		// Token: 0x040000BB RID: 187
		AbortPhase = 4,
		// Token: 0x040000BC RID: 188
		AllPhases = 7,
		// Token: 0x040000BD RID: 189
		FailIfInDoubtsRemain = 16
	}
}
