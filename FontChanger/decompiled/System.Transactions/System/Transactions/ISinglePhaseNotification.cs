using System;

namespace System.Transactions
{
	// Token: 0x02000017 RID: 23
	public interface ISinglePhaseNotification : IEnlistmentNotification
	{
		// Token: 0x06000037 RID: 55
		void SinglePhaseCommit(SinglePhaseEnlistment singlePhaseEnlistment);
	}
}
