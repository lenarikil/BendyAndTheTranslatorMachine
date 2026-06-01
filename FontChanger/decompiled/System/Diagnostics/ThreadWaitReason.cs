using System;

namespace System.Diagnostics
{
	// Token: 0x02000283 RID: 643
	public enum ThreadWaitReason
	{
		// Token: 0x04000B79 RID: 2937
		EventPairHigh = 7,
		// Token: 0x04000B7A RID: 2938
		EventPairLow,
		// Token: 0x04000B7B RID: 2939
		ExecutionDelay = 4,
		// Token: 0x04000B7C RID: 2940
		Executive = 0,
		// Token: 0x04000B7D RID: 2941
		FreePage,
		// Token: 0x04000B7E RID: 2942
		LpcReceive = 9,
		// Token: 0x04000B7F RID: 2943
		LpcReply,
		// Token: 0x04000B80 RID: 2944
		PageIn = 2,
		// Token: 0x04000B81 RID: 2945
		PageOut = 12,
		// Token: 0x04000B82 RID: 2946
		Suspended = 5,
		// Token: 0x04000B83 RID: 2947
		SystemAllocation = 3,
		// Token: 0x04000B84 RID: 2948
		Unknown = 13,
		// Token: 0x04000B85 RID: 2949
		UserRequest = 6,
		// Token: 0x04000B86 RID: 2950
		VirtualMemory = 11
	}
}
