using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x0200030E RID: 782
	[Serializable]
	public class CodeExpressionCollection : CollectionBase
	{
		// Token: 0x060018DF RID: 6367 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeExpressionCollection()
		{
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x0005FBB5 File Offset: 0x0005DDB5
		public CodeExpressionCollection(CodeExpressionCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x0005FBC4 File Offset: 0x0005DDC4
		public CodeExpressionCollection(CodeExpression[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170004EA RID: 1258
		public CodeExpression this[int index]
		{
			get
			{
				return (CodeExpression)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeExpression value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x0005FBE8 File Offset: 0x0005DDE8
		public void AddRange(CodeExpression[] value)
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

		// Token: 0x060018E6 RID: 6374 RVA: 0x0005FC1C File Offset: 0x0005DE1C
		public void AddRange(CodeExpressionCollection value)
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

		// Token: 0x060018E7 RID: 6375 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeExpression value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeExpression[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeExpression value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeExpression value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeExpression value)
		{
			base.List.Remove(value);
		}
	}
}
