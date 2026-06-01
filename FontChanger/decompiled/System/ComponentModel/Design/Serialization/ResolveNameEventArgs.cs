using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000490 RID: 1168
	public class ResolveNameEventArgs : EventArgs
	{
		// Token: 0x0600254F RID: 9551 RVA: 0x00083278 File Offset: 0x00081478
		public ResolveNameEventArgs(string name)
		{
			this.Name = name;
			this.Value = null;
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x0008328E File Offset: 0x0008148E
		public string Name { get; }

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06002551 RID: 9553 RVA: 0x00083296 File Offset: 0x00081496
		// (set) Token: 0x06002552 RID: 9554 RVA: 0x0008329E File Offset: 0x0008149E
		public object Value { get; set; }
	}
}
