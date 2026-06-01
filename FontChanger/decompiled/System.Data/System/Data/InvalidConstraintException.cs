using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x0200008D RID: 141
	[Serializable]
	public class InvalidConstraintException : DataException
	{
		// Token: 0x060006E8 RID: 1768 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected InvalidConstraintException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0001A6CD File Offset: 0x000188CD
		public InvalidConstraintException()
			: base("Invalid constraint.")
		{
			base.HResult = -2146232028;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0001A6E5 File Offset: 0x000188E5
		public InvalidConstraintException(string s)
			: base(s)
		{
			base.HResult = -2146232028;
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0001A6F9 File Offset: 0x000188F9
		public InvalidConstraintException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232028;
		}
	}
}
