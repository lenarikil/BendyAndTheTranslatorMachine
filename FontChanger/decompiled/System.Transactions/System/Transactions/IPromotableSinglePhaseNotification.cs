using System;

namespace System.Transactions
{
	// Token: 0x02000015 RID: 21
	public interface IPromotableSinglePhaseNotification : ITransactionPromoter
	{
		// Token: 0x06000033 RID: 51
		void Initialize();

		// Token: 0x06000034 RID: 52
		void Rollback(SinglePhaseEnlistment singlePhaseEnlistment);

		// Token: 0x06000035 RID: 53
		void SinglePhaseCommit(SinglePhaseEnlistment singlePhaseEnlistment);
	}
}
