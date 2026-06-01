using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000451 RID: 1105
	public class DesignerEventArgs : EventArgs
	{
		// Token: 0x060023EE RID: 9198 RVA: 0x0008180E File Offset: 0x0007FA0E
		public DesignerEventArgs(IDesignerHost host)
		{
			this.Designer = host;
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x060023EF RID: 9199 RVA: 0x0008181D File Offset: 0x0007FA1D
		public IDesignerHost Designer { get; }
	}
}
