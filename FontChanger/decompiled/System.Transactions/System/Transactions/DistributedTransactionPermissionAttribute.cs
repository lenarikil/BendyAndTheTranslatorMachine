using System;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Transactions
{
	// Token: 0x02000031 RID: 49
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
	public sealed class DistributedTransactionPermissionAttribute : CodeAccessSecurityAttribute
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x000021EE File Offset: 0x000003EE
		public DistributedTransactionPermissionAttribute(SecurityAction action)
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00003476 File Offset: 0x00001676
		public override IPermission CreatePermission()
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}
}
