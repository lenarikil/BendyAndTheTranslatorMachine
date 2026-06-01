using System;

namespace System.Transactions
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public sealed class SubordinateTransaction : Transaction
	{
		// Token: 0x0600004C RID: 76 RVA: 0x000022D4 File Offset: 0x000004D4
		public SubordinateTransaction(IsolationLevel isoLevel, ISimpleTransactionSuperior superior)
			: base(isoLevel)
		{
			throw new NotImplementedException();
		}
	}
}
