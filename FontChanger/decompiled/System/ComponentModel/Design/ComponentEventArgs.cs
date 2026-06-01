using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000444 RID: 1092
	public class ComponentEventArgs : EventArgs
	{
		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x0600239D RID: 9117 RVA: 0x00081169 File Offset: 0x0007F369
		public virtual IComponent Component { get; }

		// Token: 0x0600239E RID: 9118 RVA: 0x00081171 File Offset: 0x0007F371
		public ComponentEventArgs(IComponent component)
		{
			this.Component = component;
		}
	}
}
