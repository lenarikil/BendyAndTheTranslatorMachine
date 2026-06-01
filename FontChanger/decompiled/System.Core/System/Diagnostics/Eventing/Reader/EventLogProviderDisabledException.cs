using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003A7 RID: 935
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class EventLogProviderDisabledException : EventLogException
	{
		// Token: 0x06001BC5 RID: 7109 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogProviderDisabledException()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x0000235B File Offset: 0x0000055B
		protected EventLogProviderDisabledException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogProviderDisabledException(string message)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogProviderDisabledException(string message, Exception innerException)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
