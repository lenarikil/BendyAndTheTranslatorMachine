using System;
using System.Runtime.Serialization;

namespace System.Configuration.Provider
{
	// Token: 0x02000079 RID: 121
	[Serializable]
	public class ProviderException : Exception
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x0000B15D File Offset: 0x0000935D
		public ProviderException()
		{
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000B165 File Offset: 0x00009365
		protected ProviderException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000B16F File Offset: 0x0000936F
		public ProviderException(string message)
			: base(message)
		{
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000B178 File Offset: 0x00009378
		public ProviderException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
