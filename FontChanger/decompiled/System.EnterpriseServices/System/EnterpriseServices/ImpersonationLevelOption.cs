using System;

namespace System.EnterpriseServices
{
	// Token: 0x0200002E RID: 46
	[Serializable]
	public enum ImpersonationLevelOption
	{
		// Token: 0x04000057 RID: 87
		Anonymous = 1,
		// Token: 0x04000058 RID: 88
		Default = 0,
		// Token: 0x04000059 RID: 89
		Delegate = 4,
		// Token: 0x0400005A RID: 90
		Identify = 2,
		// Token: 0x0400005B RID: 91
		Impersonate
	}
}
