using System;

namespace System.Drawing.Imaging
{
	// Token: 0x0200010B RID: 267
	[Flags]
	public enum ImageFlags
	{
		// Token: 0x040009CE RID: 2510
		None = 0,
		// Token: 0x040009CF RID: 2511
		Scalable = 1,
		// Token: 0x040009D0 RID: 2512
		HasAlpha = 2,
		// Token: 0x040009D1 RID: 2513
		HasTranslucent = 4,
		// Token: 0x040009D2 RID: 2514
		PartiallyScalable = 8,
		// Token: 0x040009D3 RID: 2515
		ColorSpaceRgb = 16,
		// Token: 0x040009D4 RID: 2516
		ColorSpaceCmyk = 32,
		// Token: 0x040009D5 RID: 2517
		ColorSpaceGray = 64,
		// Token: 0x040009D6 RID: 2518
		ColorSpaceYcbcr = 128,
		// Token: 0x040009D7 RID: 2519
		ColorSpaceYcck = 256,
		// Token: 0x040009D8 RID: 2520
		HasRealDpi = 4096,
		// Token: 0x040009D9 RID: 2521
		HasRealPixelSize = 8192,
		// Token: 0x040009DA RID: 2522
		ReadOnly = 65536,
		// Token: 0x040009DB RID: 2523
		Caching = 131072
	}
}
