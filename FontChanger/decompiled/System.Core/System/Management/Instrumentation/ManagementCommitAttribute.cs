using System;
using System.Security.Permissions;

namespace System.Management.Instrumentation
{
	// Token: 0x0200037C RID: 892
	[AttributeUsage(AttributeTargets.Method)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ManagementCommitAttribute : ManagementMemberAttribute
	{
	}
}
