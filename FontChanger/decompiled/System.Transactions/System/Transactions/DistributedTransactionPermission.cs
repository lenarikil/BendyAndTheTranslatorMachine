using System;
using System.Security;
using System.Security.Permissions;
using Unity;

namespace System.Transactions
{
	// Token: 0x02000030 RID: 48
	[Serializable]
	public sealed class DistributedTransactionPermission : CodeAccessPermission, IUnrestrictedPermission
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x000021C9 File Offset: 0x000003C9
		public DistributedTransactionPermission(PermissionState state)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00003476 File Offset: 0x00001676
		public override IPermission Copy()
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000021C9 File Offset: 0x000003C9
		public override void FromXml(SecurityElement securityElement)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00003476 File Offset: 0x00001676
		public override IPermission Intersect(IPermission target)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003480 File Offset: 0x00001680
		public override bool IsSubsetOf(IPermission target)
		{
			ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000349C File Offset: 0x0000169C
		public bool IsUnrestricted()
		{
			ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00003476 File Offset: 0x00001676
		public override SecurityElement ToXml()
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}
}
