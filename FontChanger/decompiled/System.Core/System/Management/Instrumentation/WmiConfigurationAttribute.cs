using System;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x02000389 RID: 905
	[AttributeUsage(AttributeTargets.Assembly)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class WmiConfigurationAttribute : Attribute
	{
		// Token: 0x06001B22 RID: 6946 RVA: 0x00003A59 File Offset: 0x00001C59
		public WmiConfigurationAttribute(string scope)
		{
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B24 RID: 6948 RVA: 0x00003A59 File Offset: 0x00001C59
		public string HostingGroup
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

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x0005A25C File Offset: 0x0005845C
		// (set) Token: 0x06001B26 RID: 6950 RVA: 0x00003A59 File Offset: 0x00001C59
		public ManagementHostingModel HostingModel
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return ManagementHostingModel.Decoupled;
			}
			set
			{
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001B27 RID: 6951 RVA: 0x0005A278 File Offset: 0x00058478
		// (set) Token: 0x06001B28 RID: 6952 RVA: 0x00003A59 File Offset: 0x00001C59
		public bool IdentifyLevel
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
			set
			{
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B2A RID: 6954 RVA: 0x00003A59 File Offset: 0x00001C59
		public string NamespaceSecurity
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

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001B2B RID: 6955 RVA: 0x0005A05A File Offset: 0x0005825A
		public string Scope
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001B2C RID: 6956 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B2D RID: 6957 RVA: 0x00003A59 File Offset: 0x00001C59
		public string SecurityRestriction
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
