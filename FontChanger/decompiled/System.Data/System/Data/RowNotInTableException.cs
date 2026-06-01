using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000091 RID: 145
	[Serializable]
	public class RowNotInTableException : DataException
	{
		// Token: 0x060006F8 RID: 1784 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected RowNotInTableException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001A7D1 File Offset: 0x000189D1
		public RowNotInTableException()
			: base("Row not found in table.")
		{
			base.HResult = -2146232024;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0001A7E9 File Offset: 0x000189E9
		public RowNotInTableException(string s)
			: base(s)
		{
			base.HResult = -2146232024;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001A7FD File Offset: 0x000189FD
		public RowNotInTableException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232024;
		}
	}
}
