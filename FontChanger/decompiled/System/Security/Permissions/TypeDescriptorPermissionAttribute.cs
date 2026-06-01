using System;
using Unity;

namespace System.Security.Permissions
{
	// Token: 0x0200087C RID: 2172
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class TypeDescriptorPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060044C3 RID: 17603 RVA: 0x00003917 File Offset: 0x00001B17
		public TypeDescriptorPermissionAttribute(SecurityAction action)
		{
		}

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x060044C4 RID: 17604 RVA: 0x000ED270 File Offset: 0x000EB470
		// (set) Token: 0x060044C5 RID: 17605 RVA: 0x00003917 File Offset: 0x00001B17
		public TypeDescriptorPermissionFlags Flags
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return TypeDescriptorPermissionFlags.NoFlags;
			}
			set
			{
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x060044C6 RID: 17606 RVA: 0x000ED28C File Offset: 0x000EB48C
		// (set) Token: 0x060044C7 RID: 17607 RVA: 0x00003917 File Offset: 0x00001B17
		public bool RestrictedRegistrationAccess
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

		// Token: 0x060044C8 RID: 17608 RVA: 0x00032884 File Offset: 0x00030A84
		public override IPermission CreatePermission()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}
}
