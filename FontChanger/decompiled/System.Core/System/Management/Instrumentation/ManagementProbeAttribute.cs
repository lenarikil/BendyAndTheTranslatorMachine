using System;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x02000385 RID: 901
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ManagementProbeAttribute : ManagementMemberAttribute
	{
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B18 RID: 6936 RVA: 0x00003A59 File Offset: 0x00001C59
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
