using System;
using System.Security;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x02000028 RID: 40
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class ConfigurationPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06000162 RID: 354 RVA: 0x000062BF File Offset: 0x000044BF
		public ConfigurationPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000062C8 File Offset: 0x000044C8
		public override IPermission CreatePermission()
		{
			return new ConfigurationPermission(base.Unrestricted ? PermissionState.Unrestricted : PermissionState.None);
		}
	}
}
