using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020000F3 RID: 243
	[Serializable]
	public class SyntaxErrorException : InvalidExpressionException
	{
		// Token: 0x06000E62 RID: 3682 RVA: 0x0003CC16 File Offset: 0x0003AE16
		protected SyntaxErrorException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0003CC20 File Offset: 0x0003AE20
		public SyntaxErrorException()
		{
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0003CC28 File Offset: 0x0003AE28
		public SyntaxErrorException(string s)
			: base(s)
		{
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0003CC31 File Offset: 0x0003AE31
		public SyntaxErrorException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
