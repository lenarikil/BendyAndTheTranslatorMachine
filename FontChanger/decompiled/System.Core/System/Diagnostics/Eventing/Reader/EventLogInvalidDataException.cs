using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003A3 RID: 931
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class EventLogInvalidDataException : EventLogException
	{
		// Token: 0x06001BB6 RID: 7094 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogInvalidDataException()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x0000235B File Offset: 0x0000055B
		protected EventLogInvalidDataException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogInvalidDataException(string message)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogInvalidDataException(string message, Exception innerException)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
