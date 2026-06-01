using System;
using System.Security.Permissions;
using Unity;

namespace System.Management.Instrumentation
{
	// Token: 0x02000380 RID: 896
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ManagementEntityAttribute : Attribute
	{
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x0005A224 File Offset: 0x00058424
		// (set) Token: 0x06001B0B RID: 6923 RVA: 0x00003A59 File Offset: 0x00001C59
		public bool External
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

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x0005A05A File Offset: 0x0005825A
		// (set) Token: 0x06001B0D RID: 6925 RVA: 0x00003A59 File Offset: 0x00001C59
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

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x0005A240 File Offset: 0x00058440
		// (set) Token: 0x06001B0F RID: 6927 RVA: 0x00003A59 File Offset: 0x00001C59
		public bool Singleton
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
	}
}
