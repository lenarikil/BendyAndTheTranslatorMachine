using System;

namespace System.ComponentModel.Design
{
	// Token: 0x0200043C RID: 1084
	public class ActiveDesignerEventArgs : EventArgs
	{
		// Token: 0x0600237A RID: 9082 RVA: 0x00080FBD File Offset: 0x0007F1BD
		public ActiveDesignerEventArgs(IDesignerHost oldDesigner, IDesignerHost newDesigner)
		{
			this.OldDesigner = oldDesigner;
			this.NewDesigner = newDesigner;
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x00080FD3 File Offset: 0x0007F1D3
		public IDesignerHost OldDesigner { get; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x0600237C RID: 9084 RVA: 0x00080FDB File Offset: 0x0007F1DB
		public IDesignerHost NewDesigner { get; }
	}
}
