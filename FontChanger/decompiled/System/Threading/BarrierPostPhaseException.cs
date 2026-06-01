using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Threading
{
	// Token: 0x0200017C RID: 380
	[Serializable]
	public class BarrierPostPhaseException : Exception
	{
		// Token: 0x06000A20 RID: 2592 RVA: 0x0002C3F7 File Offset: 0x0002A5F7
		public BarrierPostPhaseException()
			: this(null)
		{
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0002C400 File Offset: 0x0002A600
		public BarrierPostPhaseException(Exception innerException)
			: this(null, innerException)
		{
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0002C40A File Offset: 0x0002A60A
		public BarrierPostPhaseException(string message)
			: this(message, null)
		{
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0002C414 File Offset: 0x0002A614
		public BarrierPostPhaseException(string message, Exception innerException)
			: base((message == null) ? SR.GetString("The postPhaseAction failed with an exception.") : message, innerException)
		{
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0002C42D File Offset: 0x0002A62D
		[SecurityCritical]
		protected BarrierPostPhaseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
