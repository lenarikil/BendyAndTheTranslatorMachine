using System;
using System.Security;
using System.Security.Permissions;

namespace System.Drawing.Printing
{
	// Token: 0x020000C9 RID: 201
	[Serializable]
	public sealed class PrintingPermission : CodeAccessPermission, IUnrestrictedPermission
	{
		// Token: 0x06000AC4 RID: 2756 RVA: 0x0001876C File Offset: 0x0001696C
		public PrintingPermission(PrintingPermissionLevel printingLevel)
		{
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0001876C File Offset: 0x0001696C
		public PrintingPermission(PermissionState state)
		{
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x00018774 File Offset: 0x00016974
		// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x0001877C File Offset: 0x0001697C
		public PrintingPermissionLevel Level { get; set; }

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00018785 File Offset: 0x00016985
		public override IPermission Copy()
		{
			return null;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000049FE File Offset: 0x00002BFE
		public override void FromXml(SecurityElement element)
		{
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00018785 File Offset: 0x00016985
		public override IPermission Intersect(IPermission target)
		{
			return null;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0000C228 File Offset: 0x0000A428
		public override bool IsSubsetOf(IPermission target)
		{
			return false;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0000C228 File Offset: 0x0000A428
		public bool IsUnrestricted()
		{
			return false;
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00018785 File Offset: 0x00016985
		public override SecurityElement ToXml()
		{
			return null;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00018785 File Offset: 0x00016985
		public override IPermission Union(IPermission target)
		{
			return null;
		}
	}
}
