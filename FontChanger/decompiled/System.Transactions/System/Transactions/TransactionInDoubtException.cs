using System;
using System.Runtime.Serialization;

namespace System.Transactions
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class TransactionInDoubtException : TransactionException
	{
		// Token: 0x06000095 RID: 149 RVA: 0x00002B8A File Offset: 0x00000D8A
		public TransactionInDoubtException()
		{
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002B92 File Offset: 0x00000D92
		public TransactionInDoubtException(string message)
			: base(message)
		{
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002B9B File Offset: 0x00000D9B
		public TransactionInDoubtException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002BA5 File Offset: 0x00000DA5
		protected TransactionInDoubtException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
