using System;

namespace System.Diagnostics
{
	// Token: 0x02000261 RID: 609
	[Flags]
	public enum EventLogPermissionAccess
	{
		// Token: 0x04000AD1 RID: 2769
		None = 0,
		// Token: 0x04000AD2 RID: 2770
		[Obsolete]
		Browse = 2,
		// Token: 0x04000AD3 RID: 2771
		[Obsolete]
		Instrument = 6,
		// Token: 0x04000AD4 RID: 2772
		[Obsolete]
		Audit = 10,
		// Token: 0x04000AD5 RID: 2773
		Write = 16,
		// Token: 0x04000AD6 RID: 2774
		Administer = 48
	}
}
