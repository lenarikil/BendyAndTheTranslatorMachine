using System;
using System.Runtime.Serialization;

namespace System.Security.Authentication
{
	// Token: 0x0200029F RID: 671
	[Serializable]
	public class InvalidCredentialException : AuthenticationException
	{
		// Token: 0x0600151C RID: 5404 RVA: 0x00055749 File Offset: 0x00053949
		public InvalidCredentialException()
			: base(global::Locale.GetText("Invalid credentials exception."))
		{
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x0005575B File Offset: 0x0005395B
		public InvalidCredentialException(string message)
			: base(message)
		{
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x00055764 File Offset: 0x00053964
		public InvalidCredentialException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x0005576E File Offset: 0x0005396E
		protected InvalidCredentialException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
