using System;

namespace System.Data
{
	// Token: 0x0200010E RID: 270
	public class MergeFailedEventArgs : EventArgs
	{
		// Token: 0x06000F82 RID: 3970 RVA: 0x0003EC03 File Offset: 0x0003CE03
		public MergeFailedEventArgs(DataTable table, string conflict)
		{
			this.Table = table;
			this.Conflict = conflict;
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0003EC19 File Offset: 0x0003CE19
		public DataTable Table { get; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x0003EC21 File Offset: 0x0003CE21
		public string Conflict { get; }
	}
}
