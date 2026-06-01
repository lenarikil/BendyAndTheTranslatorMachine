using System;

namespace System.EnterpriseServices
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public enum SynchronizationOption
	{
		// Token: 0x0400008E RID: 142
		Disabled,
		// Token: 0x0400008F RID: 143
		NotSupported,
		// Token: 0x04000090 RID: 144
		Required = 3,
		// Token: 0x04000091 RID: 145
		RequiresNew,
		// Token: 0x04000092 RID: 146
		Supported = 2
	}
}
