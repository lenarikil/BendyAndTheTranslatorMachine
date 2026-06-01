using System;

namespace System.IO.MemoryMappedFiles
{
	// Token: 0x02000336 RID: 822
	[Flags]
	public enum MemoryMappedFileRights
	{
		// Token: 0x04000BF9 RID: 3065
		CopyOnWrite = 1,
		// Token: 0x04000BFA RID: 3066
		Write = 2,
		// Token: 0x04000BFB RID: 3067
		Read = 4,
		// Token: 0x04000BFC RID: 3068
		Execute = 8,
		// Token: 0x04000BFD RID: 3069
		Delete = 65536,
		// Token: 0x04000BFE RID: 3070
		ReadPermissions = 131072,
		// Token: 0x04000BFF RID: 3071
		ChangePermissions = 262144,
		// Token: 0x04000C00 RID: 3072
		TakeOwnership = 524288,
		// Token: 0x04000C01 RID: 3073
		ReadWrite = 6,
		// Token: 0x04000C02 RID: 3074
		ReadExecute = 12,
		// Token: 0x04000C03 RID: 3075
		ReadWriteExecute = 14,
		// Token: 0x04000C04 RID: 3076
		FullControl = 983055,
		// Token: 0x04000C05 RID: 3077
		AccessSystemSecurity = 16777216
	}
}
