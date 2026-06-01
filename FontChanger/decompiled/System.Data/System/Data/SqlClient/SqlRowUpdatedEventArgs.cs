using System;
using System.Data.Common;

namespace System.Data.SqlClient
{
	// Token: 0x02000221 RID: 545
	public sealed class SqlRowUpdatedEventArgs : RowUpdatedEventArgs
	{
		// Token: 0x06001A76 RID: 6774 RVA: 0x0007A394 File Offset: 0x00078594
		public SqlRowUpdatedEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
			: base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x0007A3A1 File Offset: 0x000785A1
		public new SqlCommand Command
		{
			get
			{
				return (SqlCommand)base.Command;
			}
		}
	}
}
