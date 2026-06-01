using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x02000810 RID: 2064
	[Serializable]
	public class SmtpFailedRecipientsException : SmtpFailedRecipientException, ISerializable
	{
		// Token: 0x06004215 RID: 16917 RVA: 0x000E48E5 File Offset: 0x000E2AE5
		public SmtpFailedRecipientsException()
		{
		}

		// Token: 0x06004216 RID: 16918 RVA: 0x000E48ED File Offset: 0x000E2AED
		public SmtpFailedRecipientsException(string message)
			: base(message)
		{
		}

		// Token: 0x06004217 RID: 16919 RVA: 0x000E48F6 File Offset: 0x000E2AF6
		public SmtpFailedRecipientsException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06004218 RID: 16920 RVA: 0x000E4900 File Offset: 0x000E2B00
		public SmtpFailedRecipientsException(string message, SmtpFailedRecipientException[] innerExceptions)
			: base(message)
		{
			this.innerExceptions = innerExceptions;
		}

		// Token: 0x06004219 RID: 16921 RVA: 0x000E4910 File Offset: 0x000E2B10
		protected SmtpFailedRecipientsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.innerExceptions = (SmtpFailedRecipientException[])info.GetValue("innerExceptions", typeof(SmtpFailedRecipientException[]));
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x0600421A RID: 16922 RVA: 0x000E4948 File Offset: 0x000E2B48
		public SmtpFailedRecipientException[] InnerExceptions
		{
			get
			{
				return this.innerExceptions;
			}
		}

		// Token: 0x0600421B RID: 16923 RVA: 0x000E4950 File Offset: 0x000E2B50
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			base.GetObjectData(serializationInfo, streamingContext);
			serializationInfo.AddValue("innerExceptions", this.innerExceptions);
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x000A7812 File Offset: 0x000A5A12
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}

		// Token: 0x04002780 RID: 10112
		private SmtpFailedRecipientException[] innerExceptions;
	}
}
