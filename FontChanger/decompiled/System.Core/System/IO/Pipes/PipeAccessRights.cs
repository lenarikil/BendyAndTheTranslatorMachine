using System;

namespace System.IO.Pipes
{
	// Token: 0x02000347 RID: 839
	[Flags]
	public enum PipeAccessRights
	{
		// Token: 0x04000C28 RID: 3112
		ReadData = 1,
		// Token: 0x04000C29 RID: 3113
		WriteData = 2,
		// Token: 0x04000C2A RID: 3114
		ReadAttributes = 128,
		// Token: 0x04000C2B RID: 3115
		WriteAttributes = 256,
		// Token: 0x04000C2C RID: 3116
		ReadExtendedAttributes = 8,
		// Token: 0x04000C2D RID: 3117
		WriteExtendedAttributes = 16,
		// Token: 0x04000C2E RID: 3118
		CreateNewInstance = 4,
		// Token: 0x04000C2F RID: 3119
		Delete = 65536,
		// Token: 0x04000C30 RID: 3120
		ReadPermissions = 131072,
		// Token: 0x04000C31 RID: 3121
		ChangePermissions = 262144,
		// Token: 0x04000C32 RID: 3122
		TakeOwnership = 524288,
		// Token: 0x04000C33 RID: 3123
		Synchronize = 1048576,
		// Token: 0x04000C34 RID: 3124
		FullControl = 2032031,
		// Token: 0x04000C35 RID: 3125
		Read = 131209,
		// Token: 0x04000C36 RID: 3126
		Write = 274,
		// Token: 0x04000C37 RID: 3127
		ReadWrite = 131483,
		// Token: 0x04000C38 RID: 3128
		AccessSystemSecurity = 16777216
	}
}
