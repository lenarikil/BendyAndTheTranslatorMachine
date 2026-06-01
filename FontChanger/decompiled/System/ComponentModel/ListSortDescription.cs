using System;

namespace System.ComponentModel
{
	// Token: 0x020003D0 RID: 976
	public class ListSortDescription
	{
		// Token: 0x06001F7F RID: 8063 RVA: 0x0006D5D0 File Offset: 0x0006B7D0
		public ListSortDescription(PropertyDescriptor property, ListSortDirection direction)
		{
			this.PropertyDescriptor = property;
			this.SortDirection = direction;
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001F80 RID: 8064 RVA: 0x0006D5E6 File Offset: 0x0006B7E6
		// (set) Token: 0x06001F81 RID: 8065 RVA: 0x0006D5EE File Offset: 0x0006B7EE
		public PropertyDescriptor PropertyDescriptor { get; set; }

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x0006D5F7 File Offset: 0x0006B7F7
		// (set) Token: 0x06001F83 RID: 8067 RVA: 0x0006D5FF File Offset: 0x0006B7FF
		public ListSortDirection SortDirection { get; set; }
	}
}
