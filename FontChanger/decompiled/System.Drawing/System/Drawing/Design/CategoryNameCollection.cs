using System;
using System.Collections;

namespace System.Drawing.Design
{
	// Token: 0x02000120 RID: 288
	public sealed class CategoryNameCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06000D6C RID: 3436 RVA: 0x0001EF88 File Offset: 0x0001D188
		public CategoryNameCollection(CategoryNameCollection value)
		{
			base.InnerList.AddRange(value);
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0001EF88 File Offset: 0x0001D188
		public CategoryNameCollection(string[] value)
		{
			base.InnerList.AddRange(value);
		}

		// Token: 0x1700039E RID: 926
		public string this[int index]
		{
			get
			{
				return (string)base.InnerList[index];
			}
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0001EFAF File Offset: 0x0001D1AF
		public bool Contains(string value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0001EFBD File Offset: 0x0001D1BD
		public void CopyTo(string[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0001EFCC File Offset: 0x0001D1CC
		public int IndexOf(string value)
		{
			return base.InnerList.IndexOf(value);
		}
	}
}
