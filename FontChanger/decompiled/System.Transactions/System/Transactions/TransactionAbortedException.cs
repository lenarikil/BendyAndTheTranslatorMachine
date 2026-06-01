using System;
using System.Runtime.Serialization;

namespace System.Transactions
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class TransactionAbortedException : TransactionException
	{
		// Token: 0x0600008A RID: 138 RVA: 0x00002B8A File Offset: 0x00000D8A
		public TransactionAbortedException()
		{
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00002B92 File Offset: 0x00000D92
		public TransactionAbortedException(string message)
			: base(message)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002B9B File Offset: 0x00000D9B
		public TransactionAbortedException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002BA5 File Offset: 0x00000DA5
		protected TransactionAbortedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
