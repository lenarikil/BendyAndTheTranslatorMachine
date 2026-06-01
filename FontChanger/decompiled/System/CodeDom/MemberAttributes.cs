using System;

namespace System.CodeDom
{
	// Token: 0x0200033F RID: 831
	public enum MemberAttributes
	{
		// Token: 0x04000E06 RID: 3590
		Abstract = 1,
		// Token: 0x04000E07 RID: 3591
		Final,
		// Token: 0x04000E08 RID: 3592
		Static,
		// Token: 0x04000E09 RID: 3593
		Override,
		// Token: 0x04000E0A RID: 3594
		Const,
		// Token: 0x04000E0B RID: 3595
		New = 16,
		// Token: 0x04000E0C RID: 3596
		Overloaded = 256,
		// Token: 0x04000E0D RID: 3597
		Assembly = 4096,
		// Token: 0x04000E0E RID: 3598
		FamilyAndAssembly = 8192,
		// Token: 0x04000E0F RID: 3599
		Family = 12288,
		// Token: 0x04000E10 RID: 3600
		FamilyOrAssembly = 16384,
		// Token: 0x04000E11 RID: 3601
		Private = 20480,
		// Token: 0x04000E12 RID: 3602
		Public = 24576,
		// Token: 0x04000E13 RID: 3603
		AccessMask = 61440,
		// Token: 0x04000E14 RID: 3604
		ScopeMask = 15,
		// Token: 0x04000E15 RID: 3605
		VTableMask = 240
	}
}
