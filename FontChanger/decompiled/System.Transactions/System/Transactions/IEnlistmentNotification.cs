using System;

namespace System.Transactions
{
	// Token: 0x02000014 RID: 20
	public interface IEnlistmentNotification
	{
		// Token: 0x0600002F RID: 47
		void Commit(Enlistment enlistment);

		// Token: 0x06000030 RID: 48
		void InDoubt(Enlistment enlistment);

		// Token: 0x06000031 RID: 49
		void Prepare(PreparingEnlistment preparingEnlistment);

		// Token: 0x06000032 RID: 50
		void Rollback(Enlistment enlistment);
	}
}
