using System;

namespace System.EnterpriseServices.CompensatingResourceManager
{
	// Token: 0x02000077 RID: 119
	[Flags]
	[Serializable]
	public enum LogRecordFlags
	{
		// Token: 0x040000C5 RID: 197
		ForgetTarget = 1,
		// Token: 0x040000C6 RID: 198
		WrittenDuringPrepare = 2,
		// Token: 0x040000C7 RID: 199
		WrittenDuringCommit = 4,
		// Token: 0x040000C8 RID: 200
		WrittenDuringAbort = 8,
		// Token: 0x040000C9 RID: 201
		WrittenDurringRecovery = 16,
		// Token: 0x040000CA RID: 202
		WrittenDuringReplay = 32,
		// Token: 0x040000CB RID: 203
		ReplayInProgress = 64
	}
}
