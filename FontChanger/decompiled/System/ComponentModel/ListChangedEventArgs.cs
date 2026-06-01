using System;

namespace System.ComponentModel
{
	// Token: 0x020003CD RID: 973
	public class ListChangedEventArgs : EventArgs
	{
		// Token: 0x06001F73 RID: 8051 RVA: 0x0006D55A File Offset: 0x0006B75A
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex)
			: this(listChangedType, newIndex, -1)
		{
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x0006D565 File Offset: 0x0006B765
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, PropertyDescriptor propDesc)
			: this(listChangedType, newIndex)
		{
			this.PropertyDescriptor = propDesc;
			this.OldIndex = newIndex;
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x0006D57D File Offset: 0x0006B77D
		public ListChangedEventArgs(ListChangedType listChangedType, PropertyDescriptor propDesc)
		{
			this.ListChangedType = listChangedType;
			this.PropertyDescriptor = propDesc;
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x0006D593 File Offset: 0x0006B793
		public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, int oldIndex)
		{
			this.ListChangedType = listChangedType;
			this.NewIndex = newIndex;
			this.OldIndex = oldIndex;
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001F77 RID: 8055 RVA: 0x0006D5B0 File Offset: 0x0006B7B0
		public ListChangedType ListChangedType { get; }

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x0006D5B8 File Offset: 0x0006B7B8
		public int NewIndex { get; }

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001F79 RID: 8057 RVA: 0x0006D5C0 File Offset: 0x0006B7C0
		public int OldIndex { get; }

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001F7A RID: 8058 RVA: 0x0006D5C8 File Offset: 0x0006B7C8
		public PropertyDescriptor PropertyDescriptor { get; }
	}
}
