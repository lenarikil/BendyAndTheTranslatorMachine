using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000088 RID: 136
	[Serializable]
	public class DataException : SystemException
	{
		// Token: 0x060006D4 RID: 1748 RVA: 0x00010C10 File Offset: 0x0000EE10
		protected DataException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0001A589 File Offset: 0x00018789
		public DataException()
			: base("Data Exception.")
		{
			base.HResult = -2146232032;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0001A5A1 File Offset: 0x000187A1
		public DataException(string s)
			: base(s)
		{
			base.HResult = -2146232032;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0001A5B5 File Offset: 0x000187B5
		public DataException(string s, Exception innerException)
			: base(s, innerException)
		{
		}
	}
}
