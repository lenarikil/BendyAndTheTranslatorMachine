using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x0200080F RID: 2063
	[Serializable]
	public class SmtpFailedRecipientException : SmtpException, ISerializable
	{
		// Token: 0x0600420B RID: 16907 RVA: 0x000E483E File Offset: 0x000E2A3E
		public SmtpFailedRecipientException()
		{
		}

		// Token: 0x0600420C RID: 16908 RVA: 0x000E4846 File Offset: 0x000E2A46
		public SmtpFailedRecipientException(string message)
			: base(message)
		{
		}

		// Token: 0x0600420D RID: 16909 RVA: 0x000E484F File Offset: 0x000E2A4F
		protected SmtpFailedRecipientException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.failedRecipient = info.GetString("failedRecipient");
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x000E4878 File Offset: 0x000E2A78
		public SmtpFailedRecipientException(SmtpStatusCode statusCode, string failedRecipient)
			: base(statusCode)
		{
			this.failedRecipient = failedRecipient;
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x000E4888 File Offset: 0x000E2A88
		public SmtpFailedRecipientException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06004210 RID: 16912 RVA: 0x000E4892 File Offset: 0x000E2A92
		public SmtpFailedRecipientException(string message, string failedRecipient, Exception innerException)
			: base(message, innerException)
		{
			this.failedRecipient = failedRecipient;
		}

		// Token: 0x06004211 RID: 16913 RVA: 0x000E48A3 File Offset: 0x000E2AA3
		public SmtpFailedRecipientException(SmtpStatusCode statusCode, string failedRecipient, string serverResponse)
			: base(statusCode, serverResponse)
		{
			this.failedRecipient = failedRecipient;
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06004212 RID: 16914 RVA: 0x000E48B4 File Offset: 0x000E2AB4
		public string FailedRecipient
		{
			get
			{
				return this.failedRecipient;
			}
		}

		// Token: 0x06004213 RID: 16915 RVA: 0x000E48BC File Offset: 0x000E2ABC
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			base.GetObjectData(serializationInfo, streamingContext);
			serializationInfo.AddValue("failedRecipient", this.failedRecipient);
		}

		// Token: 0x06004214 RID: 16916 RVA: 0x000A7812 File Offset: 0x000A5A12
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			this.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x0400277F RID: 10111
		private string failedRecipient;
	}
}
