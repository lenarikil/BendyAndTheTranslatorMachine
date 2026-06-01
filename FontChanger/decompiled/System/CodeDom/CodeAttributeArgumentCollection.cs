using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x020002F5 RID: 757
	[Serializable]
	public class CodeAttributeArgumentCollection : CollectionBase
	{
		// Token: 0x06001835 RID: 6197 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeAttributeArgumentCollection()
		{
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x0005F1CB File Offset: 0x0005D3CB
		public CodeAttributeArgumentCollection(CodeAttributeArgumentCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x0005F1DA File Offset: 0x0005D3DA
		public CodeAttributeArgumentCollection(CodeAttributeArgument[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170004C0 RID: 1216
		public CodeAttributeArgument this[int index]
		{
			get
			{
				return (CodeAttributeArgument)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeAttributeArgument value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x0005F1FC File Offset: 0x0005D3FC
		public void AddRange(CodeAttributeArgument[] value)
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

		// Token: 0x0600183C RID: 6204 RVA: 0x0005F230 File Offset: 0x0005D430
		public void AddRange(CodeAttributeArgumentCollection value)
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

		// Token: 0x0600183D RID: 6205 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeAttributeArgument value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeAttributeArgument[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeAttributeArgument value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeAttributeArgument value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeAttributeArgument value)
		{
			base.List.Remove(value);
		}
	}
}
