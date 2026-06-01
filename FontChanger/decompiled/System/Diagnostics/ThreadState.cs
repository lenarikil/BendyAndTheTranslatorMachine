using System;

namespace System.Diagnostics
{
	// Token: 0x02000282 RID: 642
	public enum ThreadState
	{
		// Token: 0x04000B70 RID: 2928
		Initialized,
		// Token: 0x04000B71 RID: 2929
		Ready,
		// Token: 0x04000B72 RID: 2930
		Running,
		// Token: 0x04000B73 RID: 2931
		Standby,
		// Token: 0x04000B74 RID: 2932
		Terminated,
		// Token: 0x04000B75 RID: 2933
		Transition = 6,
		// Token: 0x04000B76 RID: 2934
		Unknown,
		// Token: 0x04000B77 RID: 2935
		Wait = 5
	}
}
