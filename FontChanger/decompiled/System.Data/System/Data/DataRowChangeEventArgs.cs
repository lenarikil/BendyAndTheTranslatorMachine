using System;

namespace System.Data
{
	// Token: 0x020000C0 RID: 192
	public class DataRowChangeEventArgs : EventArgs
	{
		// Token: 0x06000BFC RID: 3068 RVA: 0x00031FD6 File Offset: 0x000301D6
		public DataRowChangeEventArgs(DataRow row, DataRowAction action)
		{
			this.Row = row;
			this.Action = action;
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x00031FEC File Offset: 0x000301EC
		public DataRow Row { get; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x00031FF4 File Offset: 0x000301F4
		public DataRowAction Action { get; }
	}
}
