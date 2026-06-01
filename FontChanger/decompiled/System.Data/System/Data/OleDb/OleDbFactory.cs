using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.OleDb
{
	// Token: 0x02000167 RID: 359
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbFactory : DbProviderFactory
	{
		// Token: 0x06001367 RID: 4967 RVA: 0x0005ADE6 File Offset: 0x00058FE6
		internal OleDbFactory()
		{
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DbCommand CreateCommand()
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DbCommandBuilder CreateCommandBuilder()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DbConnection CreateConnection()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DbConnectionStringBuilder CreateConnectionStringBuilder()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DbDataAdapter CreateDataAdapter()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DbParameter CreateParameter()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override CodeAccessPermission CreatePermission(PermissionState state)
		{
			throw ADP.OleDb();
		}

		// Token: 0x04000BD4 RID: 3028
		public static readonly OleDbFactory Instance;
	}
}
