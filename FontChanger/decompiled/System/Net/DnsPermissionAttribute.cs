using System;
using System.Security;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x0200067F RID: 1663
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class DnsPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x06003460 RID: 13408 RVA: 0x000A97B6 File Offset: 0x000A79B6
		public DnsPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000B66DF File Offset: 0x000B48DF
		public override IPermission CreatePermission()
		{
			return new DnsPermission(base.Unrestricted ? PermissionState.Unrestricted : PermissionState.None);
		}
	}
}
