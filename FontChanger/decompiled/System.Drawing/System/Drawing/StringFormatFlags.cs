using System;

namespace System.Drawing
{
	// Token: 0x0200003D RID: 61
	[Flags]
	public enum StringFormatFlags
	{
		// Token: 0x04000361 RID: 865
		DirectionRightToLeft = 1,
		// Token: 0x04000362 RID: 866
		DirectionVertical = 2,
		// Token: 0x04000363 RID: 867
		FitBlackBox = 4,
		// Token: 0x04000364 RID: 868
		DisplayFormatControl = 32,
		// Token: 0x04000365 RID: 869
		NoFontFallback = 1024,
		// Token: 0x04000366 RID: 870
		MeasureTrailingSpaces = 2048,
		// Token: 0x04000367 RID: 871
		NoWrap = 4096,
		// Token: 0x04000368 RID: 872
		LineLimit = 8192,
		// Token: 0x04000369 RID: 873
		NoClip = 16384
	}
}
