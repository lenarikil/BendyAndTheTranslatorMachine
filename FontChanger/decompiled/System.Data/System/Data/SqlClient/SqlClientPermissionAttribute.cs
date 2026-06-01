using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.SqlClient
{
	// Token: 0x02000280 RID: 640
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
	[Serializable]
	public sealed class SqlClientPermissionAttribute : DBDataPermissionAttribute
	{
		// Token: 0x06001E20 RID: 7712 RVA: 0x0005ABA6 File Offset: 0x00058DA6
		public SqlClientPermissionAttribute(SecurityAction action)
			: base(action)
		{
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x0008EF07 File Offset: 0x0008D107
		public override IPermission CreatePermission()
		{
			return new SqlClientPermission(this);
		}
	}
}
