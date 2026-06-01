using System;
using System.Runtime.Serialization;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200070D RID: 1805
	[Serializable]
	public class PingException : InvalidOperationException
	{
		// Token: 0x060039C6 RID: 14790 RVA: 0x000A7186 File Offset: 0x000A5386
		internal PingException()
		{
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x000A7197 File Offset: 0x000A5397
		protected PingException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x000A718E File Offset: 0x000A538E
		public PingException(string message)
			: base(message)
		{
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x000C8F13 File Offset: 0x000C7113
		public PingException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
