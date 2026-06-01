using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x0200008B RID: 139
	[Serializable]
	public class DuplicateNameException : DataException
	{
		// Token: 0x060006E0 RID: 1760 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected DuplicateNameException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0001A64B File Offset: 0x0001884B
		public DuplicateNameException()
			: base("Duplicate name not allowed.")
		{
			base.HResult = -2146232030;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0001A663 File Offset: 0x00018863
		public DuplicateNameException(string s)
			: base(s)
		{
			base.HResult = -2146232030;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0001A677 File Offset: 0x00018877
		public DuplicateNameException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232030;
		}
	}
}
