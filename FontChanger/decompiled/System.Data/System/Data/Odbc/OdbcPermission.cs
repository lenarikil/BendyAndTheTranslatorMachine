using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Odbc
{
	// Token: 0x02000301 RID: 769
	[Serializable]
	public sealed class OdbcPermission : DBDataPermission
	{
		// Token: 0x06002220 RID: 8736 RVA: 0x0009ED29 File Offset: 0x0009CF29
		[Obsolete("OdbcPermission() has been deprecated.  Use the OdbcPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public OdbcPermission()
			: this(PermissionState.None)
		{
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x0005AABF File Offset: 0x00058CBF
		public OdbcPermission(PermissionState state)
			: base(state)
		{
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x0009ED32 File Offset: 0x0009CF32
		[Obsolete("OdbcPermission(PermissionState state, Boolean allowBlankPassword) has been deprecated.  Use the OdbcPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public OdbcPermission(PermissionState state, bool allowBlankPassword)
			: this(state)
		{
			base.AllowBlankPassword = allowBlankPassword;
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x0005AAD8 File Offset: 0x00058CD8
		private OdbcPermission(OdbcPermission permission)
			: base(permission)
		{
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x0005AAE1 File Offset: 0x00058CE1
		internal OdbcPermission(OdbcPermissionAttribute permissionAttribute)
			: base(permissionAttribute)
		{
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x0005AAEA File Offset: 0x00058CEA
		internal OdbcPermission(OdbcConnectionString constr)
			: base(constr)
		{
			if (constr == null || constr.IsEmpty)
			{
				base.Add(ADP.StrEmpty, ADP.StrEmpty, KeyRestrictionBehavior.AllowOnly);
			}
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x0009ED44 File Offset: 0x0009CF44
		public override void Add(string connectionString, string restrictions, KeyRestrictionBehavior behavior)
		{
			DBConnectionString dbconnectionString = new DBConnectionString(connectionString, restrictions, behavior, null, true);
			base.AddPermissionEntry(dbconnectionString);
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x0009ED63 File Offset: 0x0009CF63
		public override IPermission Copy()
		{
			return new OdbcPermission(this);
		}
	}
}
