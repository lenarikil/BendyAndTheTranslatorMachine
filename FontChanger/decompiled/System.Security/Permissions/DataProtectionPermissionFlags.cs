using System;

namespace System.Security.Permissions
{
	// Token: 0x0200000B RID: 11
	[Flags]
	[Serializable]
	public enum DataProtectionPermissionFlags
	{
		// Token: 0x0400007A RID: 122
		NoFlags = 0,
		// Token: 0x0400007B RID: 123
		ProtectData = 1,
		// Token: 0x0400007C RID: 124
		UnprotectData = 2,
		// Token: 0x0400007D RID: 125
		ProtectMemory = 4,
		// Token: 0x0400007E RID: 126
		UnprotectMemory = 8,
		// Token: 0x0400007F RID: 127
		AllFlags = 15
	}
}
