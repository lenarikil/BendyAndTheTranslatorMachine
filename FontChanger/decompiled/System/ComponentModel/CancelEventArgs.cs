using System;

namespace System.ComponentModel
{
	// Token: 0x020003FB RID: 1019
	public class CancelEventArgs : EventArgs
	{
		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06002135 RID: 8501 RVA: 0x00072151 File Offset: 0x00070351
		// (set) Token: 0x06002136 RID: 8502 RVA: 0x00072159 File Offset: 0x00070359
		public bool Cancel { get; set; }

		// Token: 0x06002137 RID: 8503 RVA: 0x0000C759 File Offset: 0x0000A959
		public CancelEventArgs()
		{
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x00072162 File Offset: 0x00070362
		public CancelEventArgs(bool cancel)
		{
			this.Cancel = cancel;
		}
	}
}
