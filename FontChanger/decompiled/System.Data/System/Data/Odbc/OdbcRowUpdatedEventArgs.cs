using System;
using System.Data.Common;

namespace System.Data.Odbc
{
	// Token: 0x020002F9 RID: 761
	public sealed class OdbcRowUpdatedEventArgs : RowUpdatedEventArgs
	{
		// Token: 0x060021DB RID: 8667 RVA: 0x0007A394 File Offset: 0x00078594
		public OdbcRowUpdatedEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
			: base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x0009DCEE File Offset: 0x0009BEEE
		public new OdbcCommand Command
		{
			get
			{
				return (OdbcCommand)base.Command;
			}
		}
	}
}
