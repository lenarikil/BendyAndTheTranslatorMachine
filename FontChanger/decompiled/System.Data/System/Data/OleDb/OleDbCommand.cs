using System;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x0200015D RID: 349
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbCommand : DbCommand, IDbCommand, IDisposable, ICloneable
	{
		// Token: 0x0600129E RID: 4766 RVA: 0x0005ABDF File Offset: 0x00058DDF
		public OleDbCommand()
		{
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x0005ABE7 File Offset: 0x00058DE7
		public OleDbCommand(string cmdText)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0005ABE7 File Offset: 0x00058DE7
		public OleDbCommand(string cmdText, OleDbConnection connection)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x0005ABE7 File Offset: 0x00058DE7
		public OleDbCommand(string cmdText, OleDbConnection connection, OleDbTransaction transaction)
		{
			throw ADP.OleDb();
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x00007EED File Offset: 0x000060ED
		public override string CommandText
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012A5 RID: 4773 RVA: 0x00007EED File Offset: 0x000060ED
		public override int CommandTimeout
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012A7 RID: 4775 RVA: 0x00007EED File Offset: 0x000060ED
		public override CommandType CommandType
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x00007EED File Offset: 0x000060ED
		public new OleDbConnection Connection
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012AB RID: 4779 RVA: 0x00007EED File Offset: 0x000060ED
		protected override DbConnection DbConnection
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override DbParameterCollection DbParameterCollection
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060012AD RID: 4781 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012AE RID: 4782 RVA: 0x00007EED File Offset: 0x000060ED
		protected override DbTransaction DbTransaction
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060012AF RID: 4783 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012B0 RID: 4784 RVA: 0x00007EED File Offset: 0x000060ED
		public override bool DesignTimeVisible
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060012B1 RID: 4785 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbParameterCollection Parameters
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012B3 RID: 4787 RVA: 0x00007EED File Offset: 0x000060ED
		public new OleDbTransaction Transaction
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012B5 RID: 4789 RVA: 0x00007EED File Offset: 0x000060ED
		public override UpdateRowSource UpdatedRowSource
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00007EED File Offset: 0x000060ED
		public override void Cancel()
		{
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public OleDbCommand Clone()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override DbParameter CreateDbParameter()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbParameter CreateParameter()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override void Dispose(bool disposing)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int ExecuteNonQuery()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbDataReader ExecuteReader()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbDataReader ExecuteReader(CommandBehavior behavior)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override object ExecuteScalar()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void Prepare()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void ResetCommandTimeout()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		IDataReader IDbCommand.ExecuteReader()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		IDataReader IDbCommand.ExecuteReader(CommandBehavior behavior)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		object ICloneable.Clone()
		{
			throw ADP.OleDb();
		}
	}
}
