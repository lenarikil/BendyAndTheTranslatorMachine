using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x02000301 RID: 769
	[Serializable]
	public class CodeCommentStatementCollection : CollectionBase
	{
		// Token: 0x06001894 RID: 6292 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeCommentStatementCollection()
		{
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x0005F726 File Offset: 0x0005D926
		public CodeCommentStatementCollection(CodeCommentStatementCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x0005F735 File Offset: 0x0005D935
		public CodeCommentStatementCollection(CodeCommentStatement[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170004D4 RID: 1236
		public CodeCommentStatement this[int index]
		{
			get
			{
				return (CodeCommentStatement)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeCommentStatement value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x0005F758 File Offset: 0x0005D958
		public void AddRange(CodeCommentStatement[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x0005F78C File Offset: 0x0005D98C
		public void AddRange(CodeCommentStatementCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeCommentStatement value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeCommentStatement[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeCommentStatement value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeCommentStatement value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeCommentStatement value)
		{
			base.List.Remove(value);
		}
	}
}
