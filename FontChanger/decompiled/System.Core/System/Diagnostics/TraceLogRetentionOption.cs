using System;

namespace System.Diagnostics
{
	// Token: 0x0200038B RID: 907
	public enum TraceLogRetentionOption
	{
		// Token: 0x04000D0D RID: 3341
		LimitedCircularFiles = 1,
		// Token: 0x04000D0E RID: 3342
		LimitedSequentialFiles = 3,
		// Token: 0x04000D0F RID: 3343
		SingleFileBoundedSize,
		// Token: 0x04000D10 RID: 3344
		SingleFileUnboundedSize = 2,
		// Token: 0x04000D11 RID: 3345
		UnlimitedSequentialFiles = 0
	}
}
