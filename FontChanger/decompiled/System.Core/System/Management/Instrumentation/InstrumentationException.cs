using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x02000377 RID: 887
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class InstrumentationException : InstrumentationBaseException
	{
		// Token: 0x06001AF2 RID: 6898 RVA: 0x0000235B File Offset: 0x0000055B
		public InstrumentationException()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x0000235B File Offset: 0x0000055B
		public InstrumentationException(Exception innerException)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x0000235B File Offset: 0x0000055B
		protected InstrumentationException(SerializationInfo info, StreamingContext context)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x0000235B File Offset: 0x0000055B
		public InstrumentationException(string message)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x0000235B File Offset: 0x0000055B
		public InstrumentationException(string message, Exception innerException)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
