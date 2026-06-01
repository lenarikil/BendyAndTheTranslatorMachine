using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Diagnostics.Eventing.Reader
{
	// Token: 0x020003A2 RID: 930
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class EventLogException : Exception
	{
		// Token: 0x06001BB1 RID: 7089 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogException()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x0000235B File Offset: 0x0000055B
		protected EventLogException(int errorCode)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BB3 RID: 7091 RVA: 0x0000235B File Offset: 0x0000055B
		protected EventLogException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogException(string message)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x0000235B File Offset: 0x0000055B
		public EventLogException(string message, Exception innerException)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
