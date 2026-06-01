using System;

namespace System.Data
{
	// Token: 0x020000CC RID: 204
	public sealed class DataTableClearEventArgs : EventArgs
	{
		// Token: 0x06000C55 RID: 3157 RVA: 0x00032816 File Offset: 0x00030A16
		public DataTableClearEventArgs(DataTable dataTable)
		{
			this.Table = dataTable;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x00032825 File Offset: 0x00030A25
		public DataTable Table { get; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x0003282D File Offset: 0x00030A2D
		public string TableName
		{
			get
			{
				return this.Table.TableName;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0003283A File Offset: 0x00030A3A
		public string TableNamespace
		{
			get
			{
				return this.Table.Namespace;
			}
		}
	}
}
