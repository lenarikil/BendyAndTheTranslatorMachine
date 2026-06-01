using System;
using System.Runtime.Serialization;

namespace System.ComponentModel
{
	// Token: 0x020003C3 RID: 963
	[Serializable]
	public class InvalidAsynchronousStateException : ArgumentException
	{
		// Token: 0x06001F3B RID: 7995 RVA: 0x0006CDF5 File Offset: 0x0006AFF5
		public InvalidAsynchronousStateException()
			: this(null)
		{
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x0006855F File Offset: 0x0006675F
		public InvalidAsynchronousStateException(string message)
			: base(message)
		{
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x00068568 File Offset: 0x00066768
		public InvalidAsynchronousStateException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x00068598 File Offset: 0x00066798
		protected InvalidAsynchronousStateException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
