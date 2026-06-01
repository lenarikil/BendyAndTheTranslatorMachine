using System;
using System.Runtime.Serialization;

namespace System.Configuration
{
	// Token: 0x020001CF RID: 463
	[Serializable]
	public class SettingsPropertyNotFoundException : Exception
	{
		// Token: 0x06000C23 RID: 3107 RVA: 0x0000DC12 File Offset: 0x0000BE12
		public SettingsPropertyNotFoundException()
		{
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0000DC2F File Offset: 0x0000BE2F
		public SettingsPropertyNotFoundException(string message)
			: base(message)
		{
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0002C42D File Offset: 0x0002A62D
		protected SettingsPropertyNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000320E8 File Offset: 0x000302E8
		public SettingsPropertyNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
