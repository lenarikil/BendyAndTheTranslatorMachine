using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.SqlClient
{
	// Token: 0x0200027F RID: 639
	[Serializable]
	public sealed class SqlClientPermission : DBDataPermission
	{
		// Token: 0x06001E18 RID: 7704 RVA: 0x0008EEC2 File Offset: 0x0008D0C2
		[Obsolete("SqlClientPermission() has been deprecated.  Use the SqlClientPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public SqlClientPermission()
			: this(PermissionState.None)
		{
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x0005AABF File Offset: 0x00058CBF
		public SqlClientPermission(PermissionState state)
			: base(state)
		{
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x0008EECB File Offset: 0x0008D0CB
		[Obsolete("SqlClientPermission(PermissionState state, Boolean allowBlankPassword) has been deprecated.  Use the SqlClientPermission(PermissionState.None) constructor.  http://go.microsoft.com/fwlink/?linkid=14202", true)]
		public SqlClientPermission(PermissionState state, bool allowBlankPassword)
			: this(state)
		{
			base.AllowBlankPassword = allowBlankPassword;
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x0005AAD8 File Offset: 0x00058CD8
		private SqlClientPermission(SqlClientPermission permission)
			: base(permission)
		{
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x0005AAE1 File Offset: 0x00058CE1
		internal SqlClientPermission(SqlClientPermissionAttribute permissionAttribute)
			: base(permissionAttribute)
		{
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x0005AAEA File Offset: 0x00058CEA
		internal SqlClientPermission(SqlConnectionString constr)
			: base(constr)
		{
			if (constr == null || constr.IsEmpty)
			{
				base.Add(ADP.StrEmpty, ADP.StrEmpty, KeyRestrictionBehavior.AllowOnly);
			}
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x0008EEDC File Offset: 0x0008D0DC
		public override void Add(string connectionString, string restrictions, KeyRestrictionBehavior behavior)
		{
			DBConnectionString dbconnectionString = new DBConnectionString(connectionString, restrictions, behavior, SqlConnectionString.GetParseSynonyms(), false);
			base.AddPermissionEntry(dbconnectionString);
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x0008EEFF File Offset: 0x0008D0FF
		public override IPermission Copy()
		{
			return new SqlClientPermission(this);
		}
	}
}
