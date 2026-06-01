using System;

namespace System.Drawing.Imaging
{
	// Token: 0x02000112 RID: 274
	public enum PixelFormat
	{
		// Token: 0x04000A20 RID: 2592
		Indexed = 65536,
		// Token: 0x04000A21 RID: 2593
		Gdi = 131072,
		// Token: 0x04000A22 RID: 2594
		Alpha = 262144,
		// Token: 0x04000A23 RID: 2595
		PAlpha = 524288,
		// Token: 0x04000A24 RID: 2596
		Extended = 1048576,
		// Token: 0x04000A25 RID: 2597
		Canonical = 2097152,
		// Token: 0x04000A26 RID: 2598
		Undefined = 0,
		// Token: 0x04000A27 RID: 2599
		DontCare = 0,
		// Token: 0x04000A28 RID: 2600
		Format1bppIndexed = 196865,
		// Token: 0x04000A29 RID: 2601
		Format4bppIndexed = 197634,
		// Token: 0x04000A2A RID: 2602
		Format8bppIndexed = 198659,
		// Token: 0x04000A2B RID: 2603
		Format16bppGrayScale = 1052676,
		// Token: 0x04000A2C RID: 2604
		Format16bppRgb555 = 135173,
		// Token: 0x04000A2D RID: 2605
		Format16bppRgb565,
		// Token: 0x04000A2E RID: 2606
		Format16bppArgb1555 = 397319,
		// Token: 0x04000A2F RID: 2607
		Format24bppRgb = 137224,
		// Token: 0x04000A30 RID: 2608
		Format32bppRgb = 139273,
		// Token: 0x04000A31 RID: 2609
		Format32bppArgb = 2498570,
		// Token: 0x04000A32 RID: 2610
		Format32bppPArgb = 925707,
		// Token: 0x04000A33 RID: 2611
		Format48bppRgb = 1060876,
		// Token: 0x04000A34 RID: 2612
		Format64bppArgb = 3424269,
		// Token: 0x04000A35 RID: 2613
		Format64bppPArgb = 1851406,
		// Token: 0x04000A36 RID: 2614
		Max = 15
	}
}
