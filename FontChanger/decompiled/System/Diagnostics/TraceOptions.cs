using System;

namespace System.Diagnostics
{
	// Token: 0x02000233 RID: 563
	[Flags]
	public enum TraceOptions
	{
		// Token: 0x040009FD RID: 2557
		None = 0,
		// Token: 0x040009FE RID: 2558
		LogicalOperationStack = 1,
		// Token: 0x040009FF RID: 2559
		DateTime = 2,
		// Token: 0x04000A00 RID: 2560
		Timestamp = 4,
		// Token: 0x04000A01 RID: 2561
		ProcessId = 8,
		// Token: 0x04000A02 RID: 2562
		ThreadId = 16,
		// Token: 0x04000A03 RID: 2563
		Callstack = 32
	}
}
