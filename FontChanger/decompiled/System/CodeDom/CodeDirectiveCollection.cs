using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x0200030A RID: 778
	[Serializable]
	public class CodeDirectiveCollection : CollectionBase
	{
		// Token: 0x060018CA RID: 6346 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeDirectiveCollection()
		{
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x0005FACA File Offset: 0x0005DCCA
		public CodeDirectiveCollection(CodeDirectiveCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x0005FAD9 File Offset: 0x0005DCD9
		public CodeDirectiveCollection(CodeDirective[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170004E7 RID: 1255
		public CodeDirective this[int index]
		{
			get
			{
				return (CodeDirective)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeDirective value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x0005FAFC File Offset: 0x0005DCFC
		public void AddRange(CodeDirective[] value)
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

		// Token: 0x060018D1 RID: 6353 RVA: 0x0005FB30 File Offset: 0x0005DD30
		public void AddRange(CodeDirectiveCollection value)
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

		// Token: 0x060018D2 RID: 6354 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeDirective value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeDirective[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeDirective value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeDirective value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeDirective value)
		{
			base.List.Remove(value);
		}
	}
}
