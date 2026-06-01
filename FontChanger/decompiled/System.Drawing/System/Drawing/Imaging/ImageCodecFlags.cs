using System;

namespace System.Drawing.Imaging
{
	// Token: 0x02000108 RID: 264
	[Flags]
	public enum ImageCodecFlags
	{
		// Token: 0x040009AC RID: 2476
		Encoder = 1,
		// Token: 0x040009AD RID: 2477
		Decoder = 2,
		// Token: 0x040009AE RID: 2478
		SupportBitmap = 4,
		// Token: 0x040009AF RID: 2479
		SupportVector = 8,
		// Token: 0x040009B0 RID: 2480
		SeekableEncode = 16,
		// Token: 0x040009B1 RID: 2481
		BlockingDecode = 32,
		// Token: 0x040009B2 RID: 2482
		Builtin = 65536,
		// Token: 0x040009B3 RID: 2483
		System = 131072,
		// Token: 0x040009B4 RID: 2484
		User = 262144
	}
}
