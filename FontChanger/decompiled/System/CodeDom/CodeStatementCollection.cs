using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x0200032E RID: 814
	[Serializable]
	public class CodeStatementCollection : CollectionBase
	{
		// Token: 0x060019D2 RID: 6610 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeStatementCollection()
		{
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x00060DC9 File Offset: 0x0005EFC9
		public CodeStatementCollection(CodeStatementCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x00060DD8 File Offset: 0x0005EFD8
		public CodeStatementCollection(CodeStatement[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000535 RID: 1333
		public CodeStatement this[int index]
		{
			get
			{
				return (CodeStatement)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeStatement value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x00060DFA File Offset: 0x0005EFFA
		public int Add(CodeExpression value)
		{
			return this.Add(new CodeExpressionStatement(value));
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x00060E08 File Offset: 0x0005F008
		public void AddRange(CodeStatement[] value)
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

		// Token: 0x060019DA RID: 6618 RVA: 0x00060E3C File Offset: 0x0005F03C
		public void AddRange(CodeStatementCollection value)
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

		// Token: 0x060019DB RID: 6619 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeStatement value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeStatement[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeStatement value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeStatement value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeStatement value)
		{
			base.List.Remove(value);
		}
	}
}
