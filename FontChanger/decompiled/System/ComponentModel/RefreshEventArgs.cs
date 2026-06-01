using System;

namespace System.ComponentModel
{
	// Token: 0x020003E7 RID: 999
	public class RefreshEventArgs : EventArgs
	{
		// Token: 0x060020C9 RID: 8393 RVA: 0x00071730 File Offset: 0x0006F930
		public RefreshEventArgs(object componentChanged)
		{
			this.ComponentChanged = componentChanged;
			this.TypeChanged = componentChanged.GetType();
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x0007174B File Offset: 0x0006F94B
		public RefreshEventArgs(Type typeChanged)
		{
			this.TypeChanged = typeChanged;
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060020CB RID: 8395 RVA: 0x0007175A File Offset: 0x0006F95A
		public object ComponentChanged { get; }

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060020CC RID: 8396 RVA: 0x00071762 File Offset: 0x0006F962
		public Type TypeChanged { get; }
	}
}
