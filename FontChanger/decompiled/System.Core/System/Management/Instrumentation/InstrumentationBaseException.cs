using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x02000378 RID: 888
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class InstrumentationBaseException : Exception
	{
		// Token: 0x06001AF7 RID: 6903 RVA: 0x0000235B File Offset: 0x0000055B
		public InstrumentationBaseException()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x0000235B File Offset: 0x0000055B
		protected InstrumentationBaseException(SerializationInfo info, StreamingContext context)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x0000235B File Offset: 0x0000055B
		public InstrumentationBaseException(string message)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x0000235B File Offset: 0x0000055B
		public InstrumentationBaseException(string message, Exception innerException)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
