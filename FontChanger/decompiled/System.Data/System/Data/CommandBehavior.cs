using System;

namespace System.Data
{
	// Token: 0x020000A4 RID: 164
	[Flags]
	public enum CommandBehavior
	{
		// Token: 0x04000762 RID: 1890
		Default = 0,
		// Token: 0x04000763 RID: 1891
		SingleResult = 1,
		// Token: 0x04000764 RID: 1892
		SchemaOnly = 2,
		// Token: 0x04000765 RID: 1893
		KeyInfo = 4,
		// Token: 0x04000766 RID: 1894
		SingleRow = 8,
		// Token: 0x04000767 RID: 1895
		SequentialAccess = 16,
		// Token: 0x04000768 RID: 1896
		CloseConnection = 32
	}
}
