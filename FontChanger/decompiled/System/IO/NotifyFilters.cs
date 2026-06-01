using System;

namespace System.IO
{
	// Token: 0x02000523 RID: 1315
	[Flags]
	public enum NotifyFilters
	{
		// Token: 0x040016E6 RID: 5862
		Attributes = 4,
		// Token: 0x040016E7 RID: 5863
		CreationTime = 64,
		// Token: 0x040016E8 RID: 5864
		DirectoryName = 2,
		// Token: 0x040016E9 RID: 5865
		FileName = 1,
		// Token: 0x040016EA RID: 5866
		LastAccess = 32,
		// Token: 0x040016EB RID: 5867
		LastWrite = 16,
		// Token: 0x040016EC RID: 5868
		Security = 256,
		// Token: 0x040016ED RID: 5869
		Size = 8
	}
}
