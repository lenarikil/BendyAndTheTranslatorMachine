using System;
using System.Runtime.Serialization;

namespace System.Transactions
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class TransactionException : SystemException
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00002BCE File Offset: 0x00000DCE
		public TransactionException()
		{
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00002BD6 File Offset: 0x00000DD6
		public TransactionException(string message)
			: base(message)
		{
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002BDF File Offset: 0x00000DDF
		public TransactionException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00002BE9 File Offset: 0x00000DE9
		protected TransactionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
