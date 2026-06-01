using System;

namespace System.Security.Permissions
{
	// Token: 0x0200029A RID: 666
	[Flags]
	[Serializable]
	public enum StorePermissionFlags
	{
		// Token: 0x04000BC7 RID: 3015
		NoFlags = 0,
		// Token: 0x04000BC8 RID: 3016
		CreateStore = 1,
		// Token: 0x04000BC9 RID: 3017
		DeleteStore = 2,
		// Token: 0x04000BCA RID: 3018
		EnumerateStores = 4,
		// Token: 0x04000BCB RID: 3019
		OpenStore = 16,
		// Token: 0x04000BCC RID: 3020
		AddToStore = 32,
		// Token: 0x04000BCD RID: 3021
		RemoveFromStore = 64,
		// Token: 0x04000BCE RID: 3022
		EnumerateCertificates = 128,
		// Token: 0x04000BCF RID: 3023
		AllFlags = 247
	}
}
