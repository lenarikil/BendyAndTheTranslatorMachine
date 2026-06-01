using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x02000136 RID: 310
	[Serializable]
	public class StrongTypingException : DataException
	{
		// Token: 0x060010AF RID: 4271 RVA: 0x0001A5BF File Offset: 0x000187BF
		protected StrongTypingException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x00045C17 File Offset: 0x00043E17
		public StrongTypingException()
		{
			base.HResult = -2146232021;
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x00045C2A File Offset: 0x00043E2A
		public StrongTypingException(string message)
			: base(message)
		{
			base.HResult = -2146232021;
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x00045C3E File Offset: 0x00043E3E
		public StrongTypingException(string s, Exception innerException)
			: base(s, innerException)
		{
			base.HResult = -2146232021;
		}
	}
}
