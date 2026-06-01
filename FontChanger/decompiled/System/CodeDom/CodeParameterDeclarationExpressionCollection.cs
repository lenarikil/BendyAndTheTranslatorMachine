using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x02000322 RID: 802
	[Serializable]
	public class CodeParameterDeclarationExpressionCollection : CollectionBase
	{
		// Token: 0x06001996 RID: 6550 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeParameterDeclarationExpressionCollection()
		{
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x00060AF5 File Offset: 0x0005ECF5
		public CodeParameterDeclarationExpressionCollection(CodeParameterDeclarationExpressionCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x00060B04 File Offset: 0x0005ED04
		public CodeParameterDeclarationExpressionCollection(CodeParameterDeclarationExpression[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000525 RID: 1317
		public CodeParameterDeclarationExpression this[int index]
		{
			get
			{
				return (CodeParameterDeclarationExpression)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeParameterDeclarationExpression value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x00060B28 File Offset: 0x0005ED28
		public void AddRange(CodeParameterDeclarationExpression[] value)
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

		// Token: 0x0600199D RID: 6557 RVA: 0x00060B5C File Offset: 0x0005ED5C
		public void AddRange(CodeParameterDeclarationExpressionCollection value)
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

		// Token: 0x0600199E RID: 6558 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeParameterDeclarationExpression value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeParameterDeclarationExpression[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeParameterDeclarationExpression value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeParameterDeclarationExpression value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeParameterDeclarationExpression value)
		{
			base.List.Remove(value);
		}
	}
}
