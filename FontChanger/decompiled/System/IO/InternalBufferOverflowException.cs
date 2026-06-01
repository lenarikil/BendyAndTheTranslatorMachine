using System;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x02000518 RID: 1304
	[Serializable]
	public class InternalBufferOverflowException : SystemException
	{
		// Token: 0x06002A4C RID: 10828 RVA: 0x000918D5 File Offset: 0x0008FAD5
		public InternalBufferOverflowException()
			: base("Internal buffer overflow occurred.")
		{
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x0002F15C File Offset: 0x0002D35C
		public InternalBufferOverflowException(string message)
			: base(message)
		{
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x0005573F File Offset: 0x0005393F
		protected InternalBufferOverflowException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x0002F191 File Offset: 0x0002D391
		public InternalBufferOverflowException(string message, Exception inner)
			: base(message, inner)
		{
		}
	}
}
