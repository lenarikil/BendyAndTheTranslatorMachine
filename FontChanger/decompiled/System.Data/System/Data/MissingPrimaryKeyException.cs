using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x0200008E RID: 142
	[Serializable]
	public class MissingPrimaryKeyException : DataException
	{
		// Token: 0x060006EC RID: 1772 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected MissingPrimaryKeyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001A70E File Offset: 0x0001890E
		public MissingPrimaryKeyException()
			: base("Missing primary key.")
		{
			base.HResult = -2146232027;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0001A726 File Offset: 0x00018926
		public MissingPrimaryKeyException(string s)
			: base(s)
		{
			base.HResult = -2146232027;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0001A73A File Offset: 0x0001893A
		public MissingPrimaryKeyException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232027;
		}
	}
}
