using System;
using System.ComponentModel.Design;

namespace System.Drawing.Design
{
	// Token: 0x0200012B RID: 299
	public class ToolboxComponentsCreatingEventArgs : EventArgs
	{
		// Token: 0x06000DB1 RID: 3505 RVA: 0x0001F0A4 File Offset: 0x0001D2A4
		public ToolboxComponentsCreatingEventArgs(IDesignerHost host)
		{
			this.host = host;
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x0001F0B3 File Offset: 0x0001D2B3
		public IDesignerHost DesignerHost
		{
			get
			{
				return this.host;
			}
		}

		// Token: 0x04000AA3 RID: 2723
		private readonly IDesignerHost host;
	}
}
