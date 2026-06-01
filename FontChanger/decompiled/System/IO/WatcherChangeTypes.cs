using System;

namespace System.IO
{
	// Token: 0x02000528 RID: 1320
	[Flags]
	public enum WatcherChangeTypes
	{
		// Token: 0x040016FF RID: 5887
		All = 15,
		// Token: 0x04001700 RID: 5888
		Changed = 4,
		// Token: 0x04001701 RID: 5889
		Created = 1,
		// Token: 0x04001702 RID: 5890
		Deleted = 2,
		// Token: 0x04001703 RID: 5891
		Renamed = 8
	}
}
