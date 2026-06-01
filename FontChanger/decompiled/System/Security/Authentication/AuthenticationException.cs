using System;
using System.Runtime.Serialization;

namespace System.Security.Authentication
{
	// Token: 0x0200029B RID: 667
	[Serializable]
	public class AuthenticationException : SystemException
	{
		// Token: 0x06001518 RID: 5400 RVA: 0x0005572D File Offset: 0x0005392D
		public AuthenticationException()
			: base(global::Locale.GetText("Authentication exception."))
		{
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x0002F15C File Offset: 0x0002D35C
		public AuthenticationException(string message)
			: base(message)
		{
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0002F191 File Offset: 0x0002D391
		public AuthenticationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x0005573F File Offset: 0x0005393F
		protected AuthenticationException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
