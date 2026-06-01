using System;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x02000379 RID: 889
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = false)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ManagementBindAttribute : ManagementNewInstanceAttribute
	{
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001AFD RID: 6909 RVA: 0x00003A59 File Offset: 0x00001C59
		public Type Schema
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
			}
		}
	}
}
