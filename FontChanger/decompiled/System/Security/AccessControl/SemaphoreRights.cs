using System;
using System.Runtime.InteropServices;

namespace System.Security.AccessControl
{
	// Token: 0x02000290 RID: 656
	[Flags]
	[ComVisible(false)]
	public enum SemaphoreRights
	{
		// Token: 0x04000BAE RID: 2990
		Modify = 2,
		// Token: 0x04000BAF RID: 2991
		Delete = 65536,
		// Token: 0x04000BB0 RID: 2992
		ReadPermissions = 131072,
		// Token: 0x04000BB1 RID: 2993
		ChangePermissions = 262144,
		// Token: 0x04000BB2 RID: 2994
		TakeOwnership = 524288,
		// Token: 0x04000BB3 RID: 2995
		Synchronize = 1048576,
		// Token: 0x04000BB4 RID: 2996
		FullControl = 2031619
	}
}
