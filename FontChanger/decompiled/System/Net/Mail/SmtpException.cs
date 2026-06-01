using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net.Mail
{
	// Token: 0x0200080E RID: 2062
	[Serializable]
	public class SmtpException : Exception, ISerializable
	{
		// Token: 0x06004201 RID: 16897 RVA: 0x000E4746 File Offset: 0x000E2946
		public SmtpException()
			: this(SmtpStatusCode.GeneralFailure)
		{
		}

		// Token: 0x06004202 RID: 16898 RVA: 0x000E474F File Offset: 0x000E294F
		public SmtpException(SmtpStatusCode statusCode)
			: this(statusCode, "Syntax error, command unrecognized.")
		{
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x000E475D File Offset: 0x000E295D
		public SmtpException(string message)
			: this(SmtpStatusCode.GeneralFailure, message)
		{
		}

		// Token: 0x06004204 RID: 16900 RVA: 0x000E4768 File Offset: 0x000E2968
		protected SmtpException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
			try
			{
				this.statusCode = (SmtpStatusCode)serializationInfo.GetValue("Status", typeof(int));
			}
			catch (SerializationException)
			{
				this.statusCode = (SmtpStatusCode)serializationInfo.GetValue("statusCode", typeof(SmtpStatusCode));
			}
		}

		// Token: 0x06004205 RID: 16901 RVA: 0x000E47D4 File Offset: 0x000E29D4
		public SmtpException(SmtpStatusCode statusCode, string message)
			: base(message)
		{
			this.statusCode = statusCode;
		}

		// Token: 0x06004206 RID: 16902 RVA: 0x000E47E4 File Offset: 0x000E29E4
		public SmtpException(string message, Exception innerException)
			: base(message, innerException)
		{
			this.statusCode = SmtpStatusCode.GeneralFailure;
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06004207 RID: 16903 RVA: 0x000E47F5 File Offset: 0x000E29F5
		// (set) Token: 0x06004208 RID: 16904 RVA: 0x000E47FD File Offset: 0x000E29FD
		public SmtpStatusCode StatusCode
		{
			get
			{
				return this.statusCode;
			}
			set
			{
				this.statusCode = value;
			}
		}

		// Token: 0x06004209 RID: 16905 RVA: 0x000E4806 File Offset: 0x000E2A06
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			base.GetObjectData(serializationInfo, streamingContext);
			serializationInfo.AddValue("Status", this.statusCode, typeof(int));
		}

		// Token: 0x0600420A RID: 16906 RVA: 0x000A7812 File Offset: 0x000A5A12
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.GetObjectData(info, context);
		}

		// Token: 0x0400277E RID: 10110
		private SmtpStatusCode statusCode;
	}
}
