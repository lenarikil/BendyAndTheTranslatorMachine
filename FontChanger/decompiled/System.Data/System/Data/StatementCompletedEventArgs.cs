using System;

namespace System.Data
{
	// Token: 0x02000133 RID: 307
	public sealed class StatementCompletedEventArgs : EventArgs
	{
		// Token: 0x060010A9 RID: 4265 RVA: 0x00045C00 File Offset: 0x00043E00
		public StatementCompletedEventArgs(int recordCount)
		{
			this.RecordCount = recordCount;
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x00045C0F File Offset: 0x00043E0F
		public int RecordCount { get; }
	}
}
