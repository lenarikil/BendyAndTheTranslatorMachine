using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x020002EE RID: 750
	[Serializable]
	public class CodeTypeReferenceCollection : CollectionBase
	{
		// Token: 0x060017F8 RID: 6136 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeTypeReferenceCollection()
		{
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x0005EDC9 File Offset: 0x0005CFC9
		public CodeTypeReferenceCollection(CodeTypeReferenceCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x0005EDD8 File Offset: 0x0005CFD8
		public CodeTypeReferenceCollection(CodeTypeReference[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170004B2 RID: 1202
		public CodeTypeReference this[int index]
		{
			get
			{
				return (CodeTypeReference)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeTypeReference value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x0005EDFA File Offset: 0x0005CFFA
		public void Add(string value)
		{
			this.Add(new CodeTypeReference(value));
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x0005EE09 File Offset: 0x0005D009
		public void Add(Type value)
		{
			this.Add(new CodeTypeReference(value));
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x0005EE18 File Offset: 0x0005D018
		public void AddRange(CodeTypeReference[] value)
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

		// Token: 0x06001801 RID: 6145 RVA: 0x0005EE4C File Offset: 0x0005D04C
		public void AddRange(CodeTypeReferenceCollection value)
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

		// Token: 0x06001802 RID: 6146 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeTypeReference value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeTypeReference[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeTypeReference value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeTypeReference value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeTypeReference value)
		{
			base.List.Remove(value);
		}
	}
}
