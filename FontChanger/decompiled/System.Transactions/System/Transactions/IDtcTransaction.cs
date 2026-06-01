using System;
using System.Runtime.InteropServices;

namespace System.Transactions
{
	// Token: 0x02000013 RID: 19
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface IDtcTransaction
	{
		// Token: 0x0600002C RID: 44
		void Abort(IntPtr reason, int retaining, int async);

		// Token: 0x0600002D RID: 45
		void Commit(int retaining, int commitType, int reserved);

		// Token: 0x0600002E RID: 46
		void GetTransactionInfo(IntPtr transactionInformation);
	}
}
