using System;
using System.Collections;

namespace System.CodeDom
{
	// Token: 0x0200031D RID: 797
	[Serializable]
	public class CodeNamespaceCollection : CollectionBase
	{
		// Token: 0x06001957 RID: 6487 RVA: 0x0004E358 File Offset: 0x0004C558
		public CodeNamespaceCollection()
		{
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x00060659 File Offset: 0x0005E859
		public CodeNamespaceCollection(CodeNamespaceCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x00060668 File Offset: 0x0005E868
		public CodeNamespaceCollection(CodeNamespace[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000514 RID: 1300
		public CodeNamespace this[int index]
		{
			get
			{
				return (CodeNamespace)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x00051042 File Offset: 0x0004F242
		public int Add(CodeNamespace value)
		{
			return base.List.Add(value);
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x0006068C File Offset: 0x0005E88C
		public void AddRange(CodeNamespace[] value)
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

		// Token: 0x0600195E RID: 6494 RVA: 0x000606C0 File Offset: 0x0005E8C0
		public void AddRange(CodeNamespaceCollection value)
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

		// Token: 0x0600195F RID: 6495 RVA: 0x000510DC File Offset: 0x0004F2DC
		public bool Contains(CodeNamespace value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x000510EA File Offset: 0x0004F2EA
		public void CopyTo(CodeNamespace[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x000510F9 File Offset: 0x0004F2F9
		public int IndexOf(CodeNamespace value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x00051107 File Offset: 0x0004F307
		public void Insert(int index, CodeNamespace value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x00051159 File Offset: 0x0004F359
		public void Remove(CodeNamespace value)
		{
			base.List.Remove(value);
		}
	}
}
