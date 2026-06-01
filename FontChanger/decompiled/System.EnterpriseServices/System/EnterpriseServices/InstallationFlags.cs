using System;

namespace System.EnterpriseServices
{
	// Token: 0x02000030 RID: 48
	[Flags]
	[Serializable]
	public enum InstallationFlags
	{
		// Token: 0x04000060 RID: 96
		Configure = 1024,
		// Token: 0x04000061 RID: 97
		ConfigureComponentsOnly = 16,
		// Token: 0x04000062 RID: 98
		CreateTargetApplication = 2,
		// Token: 0x04000063 RID: 99
		Default = 0,
		// Token: 0x04000064 RID: 100
		ExpectExistingTypeLib = 1,
		// Token: 0x04000065 RID: 101
		FindOrCreateTargetApplication = 4,
		// Token: 0x04000066 RID: 102
		Install = 512,
		// Token: 0x04000067 RID: 103
		ReconfigureExistingApplication = 8,
		// Token: 0x04000068 RID: 104
		Register = 256,
		// Token: 0x04000069 RID: 105
		ReportWarningsToConsole = 32
	}
}
