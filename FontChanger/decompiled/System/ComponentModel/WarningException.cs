using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020003FA RID: 1018
	[Serializable]
	public class WarningException : SystemException
	{
		// Token: 0x0600212C RID: 8492 RVA: 0x00072085 File Offset: 0x00070285
		public WarningException()
			: this(null, null, null)
		{
		}

		// Token: 0x0600212D RID: 8493 RVA: 0x00072090 File Offset: 0x00070290
		public WarningException(string message)
			: this(message, null, null)
		{
		}

		// Token: 0x0600212E RID: 8494 RVA: 0x0007209B File Offset: 0x0007029B
		public WarningException(string message, string helpUrl)
			: this(message, helpUrl, null)
		{
		}

		// Token: 0x0600212F RID: 8495 RVA: 0x0002F191 File Offset: 0x0002D391
		public WarningException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06002130 RID: 8496 RVA: 0x000720A6 File Offset: 0x000702A6
		public WarningException(string message, string helpUrl, string helpTopic)
			: base(message)
		{
			this.HelpUrl = helpUrl;
			this.HelpTopic = helpTopic;
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x000720C0 File Offset: 0x000702C0
		protected WarningException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.HelpUrl = (string)info.GetValue("helpUrl", typeof(string));
			this.HelpTopic = (string)info.GetValue("helpTopic", typeof(string));
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06002132 RID: 8498 RVA: 0x00072115 File Offset: 0x00070315
		public string HelpUrl { get; }

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06002133 RID: 8499 RVA: 0x0007211D File Offset: 0x0007031D
		public string HelpTopic { get; }

		// Token: 0x06002134 RID: 8500 RVA: 0x00072125 File Offset: 0x00070325
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("helpUrl", this.HelpUrl);
			info.AddValue("helpTopic", this.HelpTopic);
		}
	}
}
