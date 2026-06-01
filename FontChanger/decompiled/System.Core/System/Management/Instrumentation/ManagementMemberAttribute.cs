using System;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x0200037B RID: 891
	[AttributeUsage(AttributeTargets.All)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public abstract class ManagementMemberAttribute : Attribute
	{
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B01 RID: 6913 RVA: 0x00003A59 File Offset: 0x00001C59
		public string Name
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
