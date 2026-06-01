using System;

namespace System.Transactions
{
	// Token: 0x02000016 RID: 22
	public interface ISimpleTransactionSuperior : ITransactionPromoter
	{
		// Token: 0x06000036 RID: 54
		void Rollback();
	}
}
