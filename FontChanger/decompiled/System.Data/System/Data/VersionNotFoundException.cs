using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000092 RID: 146
	[Serializable]
	public class VersionNotFoundException : DataException
	{
		// Token: 0x060006FC RID: 1788 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected VersionNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0001A812 File Offset: 0x00018A12
		public VersionNotFoundException()
			: base("Version not found.")
		{
			base.HResult = -2146232023;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001A82A File Offset: 0x00018A2A
		public VersionNotFoundException(string s)
			: base(s)
		{
			base.HResult = -2146232023;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0001A83E File Offset: 0x00018A3E
		public VersionNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2146232023;
		}
	}
}
