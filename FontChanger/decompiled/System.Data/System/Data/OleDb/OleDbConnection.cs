using System;
using System.Data.Common;
using System.EnterpriseServices;
using System.Transactions;

namespace System.Data.OleDb
{
	// Token: 0x0200015F RID: 351
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbConnection : DbConnection, IDbConnection, IDisposable, ICloneable
	{
		// Token: 0x060012D9 RID: 4825 RVA: 0x0005AC08 File Offset: 0x00058E08
		public OleDbConnection()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0005AC08 File Offset: 0x00058E08
		public OleDbConnection(string connectionString)
		{
			throw ADP.OleDb();
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012DC RID: 4828 RVA: 0x00007EED File Offset: 0x000060ED
		public override string ConnectionString
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060012DD RID: 4829 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int ConnectionTimeout
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override string Database
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060012DF RID: 4831 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override string DataSource
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public string Provider
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060012E1 RID: 4833 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override string ServerVersion
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override ConnectionState State
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbTransaction BeginTransaction()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbTransaction BeginTransaction(IsolationLevel isolationLevel)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void ChangeDatabase(string value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void Close()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbCommand CreateCommand()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override DbCommand CreateDbCommand()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override void Dispose(bool disposing)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void EnlistDistributedTransaction(ITransaction transaction)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void EnlistTransaction(Transaction transaction)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public DataTable GetOleDbSchemaTable(Guid schema, object[] restrictions)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DataTable GetSchema()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DataTable GetSchema(string collectionName)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DataTable GetSchema(string collectionName, string[] restrictionValues)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void Open()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public static void ReleaseObjectPool()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void ResetState()
		{
			throw ADP.OleDb();
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x060012F4 RID: 4852 RVA: 0x0005AC18 File Offset: 0x00058E18
		// (remove) Token: 0x060012F5 RID: 4853 RVA: 0x0005AC50 File Offset: 0x00058E50
		public event OleDbInfoMessageEventHandler InfoMessage;

		// Token: 0x060012F6 RID: 4854 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		object ICloneable.Clone()
		{
			throw ADP.OleDb();
		}
	}
}
