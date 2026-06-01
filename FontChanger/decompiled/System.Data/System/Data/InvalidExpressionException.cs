using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020000F1 RID: 241
	[Serializable]
	public class InvalidExpressionException : DataException
	{
		// Token: 0x06000E5A RID: 3674 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected InvalidExpressionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x0003CBFB File Offset: 0x0003ADFB
		public InvalidExpressionException()
		{
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0003CC03 File Offset: 0x0003AE03
		public InvalidExpressionException(string s)
			: base(s)
		{
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x0003CC0C File Offset: 0x0003AE0C
		public InvalidExpressionException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
