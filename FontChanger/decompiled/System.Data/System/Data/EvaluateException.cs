using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020000F2 RID: 242
	[Serializable]
	public class EvaluateException : InvalidExpressionException
	{
		// Token: 0x06000E5E RID: 3678 RVA: 0x0003CC16 File Offset: 0x0003AE16
		protected EvaluateException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0003CC20 File Offset: 0x0003AE20
		public EvaluateException()
		{
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0003CC28 File Offset: 0x0003AE28
		public EvaluateException(string s)
			: base(s)
		{
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0003CC31 File Offset: 0x0003AE31
		public EvaluateException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
