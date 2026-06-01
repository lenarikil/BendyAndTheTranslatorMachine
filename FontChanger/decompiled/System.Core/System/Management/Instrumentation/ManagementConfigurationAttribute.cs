using System;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x0200037D RID: 893
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ManagementConfigurationAttribute : ManagementMemberAttribute
	{
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001B04 RID: 6916 RVA: 0x0005A208 File Offset: 0x00058408
		// (set) Token: 0x06001B05 RID: 6917 RVA: 0x00003A59 File Offset: 0x00001C59
		public ManagementConfigurationType Mode
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return ManagementConfigurationType.Apply;
			}
			set
			{
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B07 RID: 6919 RVA: 0x00003A59 File Offset: 0x00001C59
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
