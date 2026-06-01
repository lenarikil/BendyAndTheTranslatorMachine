using System;

namespace System.ComponentModel
{
	// Token: 0x0200038B RID: 907
	public class CollectionChangeEventArgs : EventArgs
	{
		// Token: 0x06001DD9 RID: 7641 RVA: 0x00069A2C File Offset: 0x00067C2C
		public CollectionChangeEventArgs(CollectionChangeAction action, object element)
		{
			this.Action = action;
			this.Element = element;
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x00069A42 File Offset: 0x00067C42
		public virtual CollectionChangeAction Action { get; }

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x00069A4A File Offset: 0x00067C4A
		public virtual object Element { get; }
	}
}
