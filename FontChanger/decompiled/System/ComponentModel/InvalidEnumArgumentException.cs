using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace System.ComponentModel
{
	// Token: 0x02000374 RID: 884
	[Serializable]
	public class InvalidEnumArgumentException : ArgumentException
	{
		// Token: 0x06001D28 RID: 7464 RVA: 0x00068556 File Offset: 0x00066756
		public InvalidEnumArgumentException()
			: this(null)
		{
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x0006855F File Offset: 0x0006675F
		public InvalidEnumArgumentException(string message)
			: base(message)
		{
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x00068568 File Offset: 0x00066768
		public InvalidEnumArgumentException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06001D2B RID: 7467 RVA: 0x00068572 File Offset: 0x00066772
		public InvalidEnumArgumentException(string argumentName, int invalidValue, Type enumClass)
			: base(SR.Format("The value of argument '{0}' ({1}) is invalid for Enum type '{2}'.", argumentName, invalidValue.ToString(CultureInfo.CurrentCulture), enumClass.Name), argumentName)
		{
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x00068598 File Offset: 0x00066798
		protected InvalidEnumArgumentException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
