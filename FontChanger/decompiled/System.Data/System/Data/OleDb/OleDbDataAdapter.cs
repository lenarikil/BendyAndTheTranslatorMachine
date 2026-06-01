using System;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x02000161 RID: 353
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbDataAdapter : DbDataAdapter, IDataAdapter, IDbDataAdapter, ICloneable
	{
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x0600130D RID: 4877 RVA: 0x00007EED File Offset: 0x000060ED
		public new OleDbCommand DeleteCommand
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x0600130F RID: 4879 RVA: 0x00007EED File Offset: 0x000060ED
		public new OleDbCommand InsertCommand
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001311 RID: 4881 RVA: 0x00007EED File Offset: 0x000060ED
		public new OleDbCommand SelectCommand
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001313 RID: 4883 RVA: 0x00007EED File Offset: 0x000060ED
		IDbCommand IDbDataAdapter.DeleteCommand
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001315 RID: 4885 RVA: 0x00007EED File Offset: 0x000060ED
		IDbCommand IDbDataAdapter.InsertCommand
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001317 RID: 4887 RVA: 0x00007EED File Offset: 0x000060ED
		IDbCommand IDbDataAdapter.SelectCommand
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001319 RID: 4889 RVA: 0x00007EED File Offset: 0x000060ED
		IDbCommand IDbDataAdapter.UpdateCommand
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x0600131B RID: 4891 RVA: 0x00007EED File Offset: 0x000060ED
		public new OleDbCommand UpdateCommand
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x0005AC92 File Offset: 0x00058E92
		public OleDbDataAdapter()
		{
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x0005AC9A File Offset: 0x00058E9A
		public OleDbDataAdapter(OleDbCommand selectCommand)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x0005AC9A File Offset: 0x00058E9A
		public OleDbDataAdapter(string selectCommandText, OleDbConnection selectConnection)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x0005AC9A File Offset: 0x00058E9A
		public OleDbDataAdapter(string selectCommandText, string selectConnectionString)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override RowUpdatedEventArgs CreateRowUpdatedEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override RowUpdatingEventArgs CreateRowUpdatingEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public int Fill(DataSet dataSet, object ADODBRecordSet, string srcTable)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public int Fill(DataTable dataTable, object ADODBRecordSet)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override void OnRowUpdated(RowUpdatedEventArgs value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override void OnRowUpdating(RowUpdatingEventArgs value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06001326 RID: 4902 RVA: 0x0005ACA8 File Offset: 0x00058EA8
		// (remove) Token: 0x06001327 RID: 4903 RVA: 0x0005ACE0 File Offset: 0x00058EE0
		public event OleDbRowUpdatedEventHandler RowUpdated;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06001328 RID: 4904 RVA: 0x0005AD18 File Offset: 0x00058F18
		// (remove) Token: 0x06001329 RID: 4905 RVA: 0x0005AD50 File Offset: 0x00058F50
		public event OleDbRowUpdatingEventHandler RowUpdating;

		// Token: 0x0600132A RID: 4906 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		object ICloneable.Clone()
		{
			throw ADP.OleDb();
		}
	}
}
