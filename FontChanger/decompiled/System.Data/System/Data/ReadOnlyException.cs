using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000090 RID: 144
	[Serializable]
	public class ReadOnlyException : DataException
	{
		// Token: 0x060006F4 RID: 1780 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected ReadOnlyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001A790 File Offset: 0x00018990
		public ReadOnlyException()
			: base("Column is marked read only.")
		{
			base.HResult = -2146232025;
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0001A7A8 File Offset: 0x000189A8
		public ReadOnlyException(string s)
			: base(s)
		{
			base.HResult = -2146232025;
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001A7BC File Offset: 0x000189BC
		public ReadOnlyException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232025;
		}
	}
}
