using System;
using System.Data.Common;

namespace System.Data.Odbc
{
	// Token: 0x020002F8 RID: 760
	public sealed class OdbcRowUpdatingEventArgs : RowUpdatingEventArgs
	{
		// Token: 0x060021D6 RID: 8662 RVA: 0x0007A3AE File Offset: 0x000785AE
		public OdbcRowUpdatingEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
			: base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060021D7 RID: 8663 RVA: 0x0009DCD3 File Offset: 0x0009BED3
		// (set) Token: 0x060021D8 RID: 8664 RVA: 0x0007A3C8 File Offset: 0x000785C8
		public new OdbcCommand Command
		{
			get
			{
				return base.Command as OdbcCommand;
			}
			set
			{
				base.Command = value;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x060021D9 RID: 8665 RVA: 0x0007A3D1 File Offset: 0x000785D1
		// (set) Token: 0x060021DA RID: 8666 RVA: 0x0009DCE0 File Offset: 0x0009BEE0
		protected override IDbCommand BaseCommand
		{
			get
			{
				return base.BaseCommand;
			}
			set
			{
				base.BaseCommand = value as OdbcCommand;
			}
		}
	}
}
