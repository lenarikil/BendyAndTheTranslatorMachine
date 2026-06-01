using System;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x02000384 RID: 900
	[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ManagementNameAttribute : Attribute
	{
		// Token: 0x06001B14 RID: 6932 RVA: 0x00003A59 File Offset: 0x00001C59
		public ManagementNameAttribute(string name)
		{
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x0005A05A File Offset: 0x0005825A
		public string Name
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}
	}
}
