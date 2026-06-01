using System;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x02000387 RID: 903
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ManagementRemoveAttribute : ManagementMemberAttribute
	{
		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B1E RID: 6942 RVA: 0x00003A59 File Offset: 0x00001C59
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
