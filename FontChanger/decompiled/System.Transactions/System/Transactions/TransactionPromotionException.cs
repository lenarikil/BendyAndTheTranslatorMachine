using System;
using System.Runtime.Serialization;

namespace System.Transactions
{
	// Token: 0x02000028 RID: 40
	[Serializable]
	public class TransactionPromotionException : TransactionException
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x00002B8A File Offset: 0x00000D8A
		public TransactionPromotionException()
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002B92 File Offset: 0x00000D92
		public TransactionPromotionException(string message)
			: base(message)
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002B9B File Offset: 0x00000D9B
		public TransactionPromotionException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00002BA5 File Offset: 0x00000DA5
		protected TransactionPromotionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
