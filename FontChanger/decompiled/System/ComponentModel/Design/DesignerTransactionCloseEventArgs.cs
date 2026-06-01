using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000449 RID: 1097
	public class DesignerTransactionCloseEventArgs : EventArgs
	{
		// Token: 0x060023B9 RID: 9145 RVA: 0x000812A3 File Offset: 0x0007F4A3
		[Obsolete("This constructor is obsolete. Use DesignerTransactionCloseEventArgs(bool, bool) instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public DesignerTransactionCloseEventArgs(bool commit)
			: this(commit, true)
		{
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x000812AD File Offset: 0x0007F4AD
		public DesignerTransactionCloseEventArgs(bool commit, bool lastTransaction)
		{
			this.TransactionCommitted = commit;
			this.LastTransaction = lastTransaction;
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060023BB RID: 9147 RVA: 0x000812C3 File Offset: 0x0007F4C3
		public bool TransactionCommitted { get; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060023BC RID: 9148 RVA: 0x000812CB File Offset: 0x0007F4CB
		public bool LastTransaction { get; }
	}
}
