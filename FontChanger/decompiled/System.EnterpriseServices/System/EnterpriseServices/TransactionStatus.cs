using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000054 RID: 84
	[ComVisible(false)]
	[Serializable]
	public enum TransactionStatus
	{
		// Token: 0x040000A8 RID: 168
		Commited,
		// Token: 0x040000A9 RID: 169
		LocallyOk,
		// Token: 0x040000AA RID: 170
		NoTransaction,
		// Token: 0x040000AB RID: 171
		Aborting,
		// Token: 0x040000AC RID: 172
		Aborted
	}
}
