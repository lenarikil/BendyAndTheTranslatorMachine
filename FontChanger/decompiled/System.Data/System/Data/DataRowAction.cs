using System;

namespace System.Data
{
	// Token: 0x020000BF RID: 191
	[Flags]
	public enum DataRowAction
	{
		// Token: 0x040007DB RID: 2011
		Nothing = 0,
		// Token: 0x040007DC RID: 2012
		Delete = 1,
		// Token: 0x040007DD RID: 2013
		Change = 2,
		// Token: 0x040007DE RID: 2014
		Rollback = 4,
		// Token: 0x040007DF RID: 2015
		Commit = 8,
		// Token: 0x040007E0 RID: 2016
		Add = 16,
		// Token: 0x040007E1 RID: 2017
		ChangeOriginal = 32,
		// Token: 0x040007E2 RID: 2018
		ChangeCurrentAndOriginal = 64
	}
}
