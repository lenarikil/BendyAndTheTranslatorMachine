using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x02000334 RID: 820
	[Serializable]
	public class CodeTypeDeclarationCollection : CollectionBase
	{
		// Token: 0x06001A01 RID: 6657 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeTypeDeclarationCollection()
		{
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x00061279 File Offset: 0x0005F479
		public CodeTypeDeclarationCollection(CodeTypeDeclarationCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x00061288 File Offset: 0x0005F488
		public CodeTypeDeclarationCollection(CodeTypeDeclaration[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000543 RID: 1347
		public CodeTypeDeclaration this[int index]
		{
			get
			{
				return (CodeTypeDeclaration)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeTypeDeclaration value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x000612AC File Offset: 0x0005F4AC
		public void AddRange(CodeTypeDeclaration[] value)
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

		// Token: 0x06001A08 RID: 6664 RVA: 0x000612E0 File Offset: 0x0005F4E0
		public void AddRange(CodeTypeDeclarationCollection value)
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

		// Token: 0x06001A09 RID: 6665 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeTypeDeclaration value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeTypeDeclaration[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeTypeDeclaration value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeTypeDeclaration value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeTypeDeclaration value)
		{
			base.List.Remove(value);
		}
	}
}
