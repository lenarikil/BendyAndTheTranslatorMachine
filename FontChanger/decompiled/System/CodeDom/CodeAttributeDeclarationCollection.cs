using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x020002F7 RID: 759
	[Serializable]
	public class CodeAttributeDeclarationCollection : CollectionBase
	{
		// Token: 0x0600184B RID: 6219 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeAttributeDeclarationCollection()
		{
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x0005F33C File Offset: 0x0005D53C
		public CodeAttributeDeclarationCollection(CodeAttributeDeclarationCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x0005F34B File Offset: 0x0005D54B
		public CodeAttributeDeclarationCollection(CodeAttributeDeclaration[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170004C4 RID: 1220
		public CodeAttributeDeclaration this[int index]
		{
			get
			{
				return (CodeAttributeDeclaration)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeAttributeDeclaration value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x0005F370 File Offset: 0x0005D570
		public void AddRange(CodeAttributeDeclaration[] value)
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

		// Token: 0x06001852 RID: 6226 RVA: 0x0005F3A4 File Offset: 0x0005D5A4
		public void AddRange(CodeAttributeDeclarationCollection value)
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

		// Token: 0x06001853 RID: 6227 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeAttributeDeclaration value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeAttributeDeclaration[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeAttributeDeclaration value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeAttributeDeclaration value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeAttributeDeclaration value)
		{
			base.List.Remove(value);
		}
	}
}
