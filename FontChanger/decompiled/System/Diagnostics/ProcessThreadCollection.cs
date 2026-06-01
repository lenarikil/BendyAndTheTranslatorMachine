using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x02000246 RID: 582
	public class ProcessThreadCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06001205 RID: 4613 RVA: 0x0004DD52 File Offset: 0x0004BF52
		protected ProcessThreadCollection()
		{
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x0004DD5A File Offset: 0x0004BF5A
		public ProcessThreadCollection(ProcessThread[] processThreads)
		{
			base.InnerList.AddRange(processThreads);
		}

		// Token: 0x1700033A RID: 826
		public ProcessThread this[int index]
		{
			get
			{
				return (ProcessThread)base.InnerList[index];
			}
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x0004E204 File Offset: 0x0004C404
		public int Add(ProcessThread thread)
		{
			return base.InnerList.Add(thread);
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x0004E212 File Offset: 0x0004C412
		public void Insert(int index, ProcessThread thread)
		{
			base.InnerList.Insert(index, thread);
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x0004DD81 File Offset: 0x0004BF81
		public int IndexOf(ProcessThread thread)
		{
			return base.InnerList.IndexOf(thread);
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x0004DD8F File Offset: 0x0004BF8F
		public bool Contains(ProcessThread thread)
		{
			return base.InnerList.Contains(thread);
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x0004E221 File Offset: 0x0004C421
		public void Remove(ProcessThread thread)
		{
			base.InnerList.Remove(thread);
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x0004DD9D File Offset: 0x0004BF9D
		public void CopyTo(ProcessThread[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}
