using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x02000337 RID: 823
	[Serializable]
	public class CodeTypeMemberCollection : CollectionBase
	{
		// Token: 0x06001A1F RID: 6687 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeTypeMemberCollection()
		{
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000614A3 File Offset: 0x0005F6A3
		public CodeTypeMemberCollection(CodeTypeMemberCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x000614B2 File Offset: 0x0005F6B2
		public CodeTypeMemberCollection(CodeTypeMember[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x1700054D RID: 1357
		public CodeTypeMember this[int index]
		{
			get
			{
				return (CodeTypeMember)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeTypeMember value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x000614D4 File Offset: 0x0005F6D4
		public void AddRange(CodeTypeMember[] value)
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

		// Token: 0x06001A26 RID: 6694 RVA: 0x00061508 File Offset: 0x0005F708
		public void AddRange(CodeTypeMemberCollection value)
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

		// Token: 0x06001A27 RID: 6695 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeTypeMember value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeTypeMember[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeTypeMember value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeTypeMember value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeTypeMember value)
		{
			base.List.Remove(value);
		}
	}
}
