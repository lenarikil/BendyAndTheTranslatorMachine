using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x02000222 RID: 546
	[Flags]
	public enum SourceLevels
	{
		// Token: 0x040009AD RID: 2477
		Off = 0,
		// Token: 0x040009AE RID: 2478
		Critical = 1,
		// Token: 0x040009AF RID: 2479
		Error = 3,
		// Token: 0x040009B0 RID: 2480
		Warning = 7,
		// Token: 0x040009B1 RID: 2481
		Information = 15,
		// Token: 0x040009B2 RID: 2482
		Verbose = 31,
		// Token: 0x040009B3 RID: 2483
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		ActivityTracing = 65280,
		// Token: 0x040009B4 RID: 2484
		All = -1
	}
}
