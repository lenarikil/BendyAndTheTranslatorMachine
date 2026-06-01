using System;
using System.Runtime.Serialization;

namespace System.Configuration
{
	// Token: 0x020001D2 RID: 466
	[Serializable]
	public class SettingsPropertyWrongTypeException : Exception
	{
		// Token: 0x06000C43 RID: 3139 RVA: 0x0000DC12 File Offset: 0x0000BE12
		public SettingsPropertyWrongTypeException()
		{
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0000DC2F File Offset: 0x0000BE2F
		public SettingsPropertyWrongTypeException(string message)
			: base(message)
		{
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0002C42D File Offset: 0x0002A62D
		protected SettingsPropertyWrongTypeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x000320E8 File Offset: 0x000302E8
		public SettingsPropertyWrongTypeException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
