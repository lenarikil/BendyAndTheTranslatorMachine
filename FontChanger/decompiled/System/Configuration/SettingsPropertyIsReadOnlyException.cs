using System;
using System.Runtime.Serialization;

namespace System.Configuration
{
	// Token: 0x020001CE RID: 462
	[Serializable]
	public class SettingsPropertyIsReadOnlyException : Exception
	{
		// Token: 0x06000C1F RID: 3103 RVA: 0x0000DC12 File Offset: 0x0000BE12
		public SettingsPropertyIsReadOnlyException()
		{
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0000DC2F File Offset: 0x0000BE2F
		public SettingsPropertyIsReadOnlyException(string message)
			: base(message)
		{
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0002C42D File Offset: 0x0002A62D
		protected SettingsPropertyIsReadOnlyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x000320E8 File Offset: 0x000302E8
		public SettingsPropertyIsReadOnlyException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
