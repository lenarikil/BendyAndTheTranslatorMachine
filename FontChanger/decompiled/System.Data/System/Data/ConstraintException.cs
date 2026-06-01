using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000089 RID: 137
	[Serializable]
	public class ConstraintException : DataException
	{
		// Token: 0x060006D8 RID: 1752 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected ConstraintException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0001A5C9 File Offset: 0x000187C9
		public ConstraintException()
			: base("Constraint Exception.")
		{
			base.HResult = -2146232022;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001A5E1 File Offset: 0x000187E1
		public ConstraintException(string s)
			: base(s)
		{
			base.HResult = -2146232022;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001A5F5 File Offset: 0x000187F5
		public ConstraintException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232022;
		}
	}
}
