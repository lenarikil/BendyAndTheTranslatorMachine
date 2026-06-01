using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x020002FD RID: 765
	[Serializable]
	public class CodeCatchClauseCollection : CollectionBase
	{
		// Token: 0x06001872 RID: 6258 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeCatchClauseCollection()
		{
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x0005F581 File Offset: 0x0005D781
		public CodeCatchClauseCollection(CodeCatchClauseCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x0005F590 File Offset: 0x0005D790
		public CodeCatchClauseCollection(CodeCatchClause[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x170004CD RID: 1229
		public CodeCatchClause this[int index]
		{
			get
			{
				return (CodeCatchClause)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeCatchClause value)
		{
			return base.List.Add(value);
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0005F5B4 File Offset: 0x0005D7B4
		public void AddRange(CodeCatchClause[] value)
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

		// Token: 0x06001879 RID: 6265 RVA: 0x0005F5E8 File Offset: 0x0005D7E8
		public void AddRange(CodeCatchClauseCollection value)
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

		// Token: 0x0600187A RID: 6266 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeCatchClause value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeCatchClause[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeCatchClause value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeCatchClause value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeCatchClause value)
		{
			base.List.Remove(value);
		}
	}
}
