using System;

namespace System.ComponentModel
{
	// Token: 0x020003AD RID: 941
	public class HandledEventArgs : EventArgs
	{
		// Token: 0x06001ED6 RID: 7894 RVA: 0x0006CC82 File Offset: 0x0006AE82
		public HandledEventArgs()
			: this(false)
		{
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x0006CC8B File Offset: 0x0006AE8B
		public HandledEventArgs(bool defaultHandledValue)
		{
			this.Handled = defaultHandledValue;
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001ED8 RID: 7896 RVA: 0x0006CC9A File Offset: 0x0006AE9A
		// (set) Token: 0x06001ED9 RID: 7897 RVA: 0x0006CCA2 File Offset: 0x0006AEA2
		public bool Handled { get; set; }
	}
}
