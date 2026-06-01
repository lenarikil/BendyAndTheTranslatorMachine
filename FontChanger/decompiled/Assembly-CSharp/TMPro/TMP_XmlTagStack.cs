using System;

namespace TMPro
{
	// Token: 0x020002C3 RID: 707
	public struct TMP_XmlTagStack<T>
	{
		// Token: 0x06001EBB RID: 7867 RVA: 0x000B05FB File Offset: 0x000AE7FB
		public TMP_XmlTagStack(T[] tagStack)
		{
			this.itemStack = tagStack;
			this.index = 0;
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000B060B File Offset: 0x000AE80B
		public void Clear()
		{
			this.index = 0;
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000B0614 File Offset: 0x000AE814
		public void SetDefault(T item)
		{
			this.itemStack[0] = item;
			this.index = 1;
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x000B062A File Offset: 0x000AE82A
		public void Add(T item)
		{
			if (this.index < this.itemStack.Length)
			{
				this.itemStack[this.index] = item;
				this.index++;
			}
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000B065C File Offset: 0x000AE85C
		public T Remove()
		{
			this.index--;
			if (this.index <= 0)
			{
				this.index = 0;
				return this.itemStack[0];
			}
			return this.itemStack[this.index - 1];
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x000B069C File Offset: 0x000AE89C
		public T CurrentItem()
		{
			if (this.index > 0)
			{
				return this.itemStack[this.index - 1];
			}
			return this.itemStack[0];
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x000B06C7 File Offset: 0x000AE8C7
		public T PreviousItem()
		{
			if (this.index > 1)
			{
				return this.itemStack[this.index - 2];
			}
			return this.itemStack[0];
		}

		// Token: 0x04001A4D RID: 6733
		public T[] itemStack;

		// Token: 0x04001A4E RID: 6734
		public int index;
	}
}
