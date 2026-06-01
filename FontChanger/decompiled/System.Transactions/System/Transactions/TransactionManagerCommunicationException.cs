using System;
using System.Runtime.Serialization;

namespace System.Transactions
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class TransactionManagerCommunicationException : TransactionException
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x00002B8A File Offset: 0x00000D8A
		public TransactionManagerCommunicationException()
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002B92 File Offset: 0x00000D92
		public TransactionManagerCommunicationException(string message)
			: base(message)
		{
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002B9B File Offset: 0x00000D9B
		public TransactionManagerCommunicationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002BA5 File Offset: 0x00000DA5
		protected TransactionManagerCommunicationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
