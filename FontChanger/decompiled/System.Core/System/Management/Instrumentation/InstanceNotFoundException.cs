using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x02000376 RID: 886
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class InstanceNotFoundException : InstrumentationException
	{
		// Token: 0x06001AEE RID: 6894 RVA: 0x0000235B File Offset: 0x0000055B
		public InstanceNotFoundException()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x0000235B File Offset: 0x0000055B
		protected InstanceNotFoundException(SerializationInfo info, StreamingContext context)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x0000235B File Offset: 0x0000055B
		public InstanceNotFoundException(string message)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x0000235B File Offset: 0x0000055B
		public InstanceNotFoundException(string message, Exception innerException)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
