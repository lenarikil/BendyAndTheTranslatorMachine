using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000398 RID: 920
	[Serializable]
	public abstract class DbException : ExternalException
	{
		// Token: 0x06002CB3 RID: 11443 RVA: 0x000BECA1 File Offset: 0x000BCEA1
		protected DbException()
		{
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000BECA9 File Offset: 0x000BCEA9
		protected DbException(string message)
			: base(message)
		{
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x000BECB2 File Offset: 0x000BCEB2
		protected DbException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000BECBC File Offset: 0x000BCEBC
		protected DbException(string message, int errorCode)
			: base(message, errorCode)
		{
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x000BECC6 File Offset: 0x000BCEC6
		protected DbException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
