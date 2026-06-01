using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Odbc
{
	// Token: 0x020002EA RID: 746
	public sealed class OdbcFactory : DbProviderFactory
	{
		// Token: 0x06002113 RID: 8467 RVA: 0x0005ADE6 File Offset: 0x00058FE6
		private OdbcFactory()
		{
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x0009A79A File Offset: 0x0009899A
		public override DbCommand CreateCommand()
		{
			return new OdbcCommand();
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x0009A7A1 File Offset: 0x000989A1
		public override DbCommandBuilder CreateCommandBuilder()
		{
			return new OdbcCommandBuilder();
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x0009A7A8 File Offset: 0x000989A8
		public override DbConnection CreateConnection()
		{
			return new OdbcConnection();
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x0009A7AF File Offset: 0x000989AF
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			return new OdbcConnectionStringBuilder();
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x0009A7B6 File Offset: 0x000989B6
		public override DbDataAdapter CreateDataAdapter()
		{
			return new OdbcDataAdapter();
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x00094874 File Offset: 0x00092A74
		public override DbParameter CreateParameter()
		{
			return new OdbcParameter();
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x0009A7BD File Offset: 0x000989BD
		public override CodeAccessPermission CreatePermission(PermissionState state)
		{
			return new OdbcPermission(state);
		}

		// Token: 0x040017BC RID: 6076
		public static readonly OdbcFactory Instance = new OdbcFactory();
	}
}
