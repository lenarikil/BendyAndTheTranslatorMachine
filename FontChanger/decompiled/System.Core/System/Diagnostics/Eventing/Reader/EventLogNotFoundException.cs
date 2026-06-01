using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003A5 RID: 933
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class EventLogNotFoundException : EventLogException
	{
		// Token: 0x06001BBE RID: 7102 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogNotFoundException()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BBF RID: 7103 RVA: 0x0000235B File Offset: 0x0000055B
		protected EventLogNotFoundException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogNotFoundException(string message)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogNotFoundException(string message, Exception innerException)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
