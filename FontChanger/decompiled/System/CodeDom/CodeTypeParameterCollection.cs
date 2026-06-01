using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x0200033A RID: 826
	[Serializable]
	public class CodeTypeParameterCollection : CollectionBase
	{
		// Token: 0x06001A3A RID: 6714 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeTypeParameterCollection()
		{
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x00061636 File Offset: 0x0005F836
		public CodeTypeParameterCollection(CodeTypeParameterCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x00061645 File Offset: 0x0005F845
		public CodeTypeParameterCollection(CodeTypeParameter[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000553 RID: 1363
		public CodeTypeParameter this[int index]
		{
			get
			{
				return (CodeTypeParameter)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeTypeParameter value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x00061667 File Offset: 0x0005F867
		public void Add(string value)
		{
			this.Add(new CodeTypeParameter(value));
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x00061678 File Offset: 0x0005F878
		public void AddRange(CodeTypeParameter[] value)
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

		// Token: 0x06001A42 RID: 6722 RVA: 0x000616AC File Offset: 0x0005F8AC
		public void AddRange(CodeTypeParameterCollection value)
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

		// Token: 0x06001A43 RID: 6723 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeTypeParameter value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeTypeParameter[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeTypeParameter value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeTypeParameter value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeTypeParameter value)
		{
			base.List.Remove(value);
		}
	}
}
