using System;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x0200015E RID: 350
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbCommandBuilder : DbCommandBuilder
	{
		// Token: 0x060012C5 RID: 4805 RVA: 0x0005ABFB File Offset: 0x00058DFB
		public OleDbCommandBuilder()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x0005ABFB File Offset: 0x00058DFB
		public OleDbCommandBuilder(OleDbDataAdapter adapter)
		{
			throw ADP.OleDb();
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060012C7 RID: 4807 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x060012C8 RID: 4808 RVA: 0x00007EED File Offset: 0x000060ED
		public new OleDbDataAdapter DataAdapter
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override void ApplyParameterInfo(DbParameter parameter, DataRow datarow, StatementType statementType, bool whereClause)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public static void DeriveParameters(OleDbCommand command)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbCommand GetDeleteCommand()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbCommand GetDeleteCommand(bool useColumnsForParameterNames)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbCommand GetInsertCommand()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbCommand GetInsertCommand(bool useColumnsForParameterNames)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override string GetParameterName(int parameterOrdinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override string GetParameterName(string parameterName)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override string GetParameterPlaceholder(int parameterOrdinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbCommand GetUpdateCommand()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbCommand GetUpdateCommand(bool useColumnsForParameterNames)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override string QuoteIdentifier(string unquotedIdentifier)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public string QuoteIdentifier(string unquotedIdentifier, OleDbConnection connection)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override void SetRowUpdatingHandler(DbDataAdapter adapter)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override string UnquoteIdentifier(string quotedIdentifier)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public string UnquoteIdentifier(string quotedIdentifier, OleDbConnection connection)
		{
			throw ADP.OleDb();
		}
	}
}
