using System;
using System.Collections;

namespace System.Drawing.Design
{
	// Token: 0x0200012D RID: 301
	public sealed class ToolboxItemCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06000DB7 RID: 3511 RVA: 0x0001EF88 File Offset: 0x0001D188
		public ToolboxItemCollection(ToolboxItemCollection value)
		{
			base.InnerList.AddRange(value);
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x0001EF88 File Offset: 0x0001D188
		public ToolboxItemCollection(ToolboxItem[] value)
		{
			base.InnerList.AddRange(value);
		}

		// Token: 0x170003AB RID: 939
		public ToolboxItem this[int index]
		{
			get
			{
				return (ToolboxItem)base.InnerList[index];
			}
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0001EFAF File Offset: 0x0001D1AF
		public bool Contains(ToolboxItem value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x0001EFBD File Offset: 0x0001D1BD
		public void CopyTo(ToolboxItem[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0001EFCC File Offset: 0x0001D1CC
		public int IndexOf(ToolboxItem value)
		{
			return base.InnerList.IndexOf(value);
		}
	}
}
