using System;
using System.Data.Common;

namespace System.Data.SqlClient
{
	// Token: 0x02000223 RID: 547
	public sealed class SqlRowUpdatingEventArgs : RowUpdatingEventArgs
	{
		// Token: 0x06001A7C RID: 6780 RVA: 0x0007A3AE File Offset: 0x000785AE
		public SqlRowUpdatingEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
			: base(row, command, statementType, tableMapping)
		{
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001A7D RID: 6781 RVA: 0x0007A3BB File Offset: 0x000785BB
		// (set) Token: 0x06001A7E RID: 6782 RVA: 0x0007A3C8 File Offset: 0x000785C8
		public new SqlCommand Command
		{
			get
			{
				return base.Command as SqlCommand;
			}
			set
			{
				base.Command = value;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001A7F RID: 6783 RVA: 0x0007A3D1 File Offset: 0x000785D1
		// (set) Token: 0x06001A80 RID: 6784 RVA: 0x0007A3D9 File Offset: 0x000785D9
		protected override IDbCommand BaseCommand
		{
			get
			{
				return base.BaseCommand;
			}
			set
			{
				base.BaseCommand = value as SqlCommand;
			}
		}
	}
}
