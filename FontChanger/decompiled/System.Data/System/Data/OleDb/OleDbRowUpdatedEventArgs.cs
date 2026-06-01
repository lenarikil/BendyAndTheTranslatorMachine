using System;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x0200016F RID: 367
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbRowUpdatedEventArgs : RowUpdatedEventArgs
	{
		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbCommand Command
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0005AE18 File Offset: 0x00059018
		public OleDbRowUpdatedEventArgs(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
			: base(null, null, StatementType.Select, null)
		{
			throw ADP.OleDb();
		}
	}
}
