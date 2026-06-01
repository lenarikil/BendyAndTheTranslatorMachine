using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020000EA RID: 234
	[Serializable]
	public class InvalidDataContractException : Exception
	{
		// Token: 0x06000D52 RID: 3410 RVA: 0x0003543B File Offset: 0x0003363B
		public InvalidDataContractException()
		{
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00035443 File Offset: 0x00033643
		public InvalidDataContractException(string message)
			: base(message)
		{
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x0003544C File Offset: 0x0003364C
		public InvalidDataContractException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00035456 File Offset: 0x00033656
		protected InvalidDataContractException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
