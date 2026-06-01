using System;

namespace System.EnterpriseServices
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public enum AuthenticationOption
	{
		// Token: 0x0400003E RID: 62
		Call = 3,
		// Token: 0x0400003F RID: 63
		Connect = 2,
		// Token: 0x04000040 RID: 64
		Default = 0,
		// Token: 0x04000041 RID: 65
		Integrity = 5,
		// Token: 0x04000042 RID: 66
		None = 1,
		// Token: 0x04000043 RID: 67
		Packet = 4,
		// Token: 0x04000044 RID: 68
		Privacy = 6
	}
}
