using System;

namespace System.IO.Pipes
{
	// Token: 0x0200034D RID: 845
	[Flags]
	public enum PipeOptions
	{
		// Token: 0x04000C4C RID: 3148
		None = 0,
		// Token: 0x04000C4D RID: 3149
		WriteThrough = -2147483648,
		// Token: 0x04000C4E RID: 3150
		Asynchronous = 1073741824,
		// Token: 0x04000C4F RID: 3151
		CurrentUserOnly = 536870912
	}
}
