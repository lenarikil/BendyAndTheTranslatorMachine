using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003AD RID: 941
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class EventLogReadingException : EventLogException
	{
		// Token: 0x06001C03 RID: 7171 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogReadingException()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x0000235B File Offset: 0x0000055B
		protected EventLogReadingException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogReadingException(string message)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogReadingException(string message, Exception innerException)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
