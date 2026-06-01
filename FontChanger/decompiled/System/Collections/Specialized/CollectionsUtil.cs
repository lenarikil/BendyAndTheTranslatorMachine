using System;

namespace System.Collections.Specialized
{
	// Token: 0x020004A2 RID: 1186
	public class CollectionsUtil
	{
		// Token: 0x0600260C RID: 9740 RVA: 0x000857E4 File Offset: 0x000839E4
		public static Hashtable CreateCaseInsensitiveHashtable()
		{
			return new Hashtable(StringComparer.CurrentCultureIgnoreCase);
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x000857F0 File Offset: 0x000839F0
		public static Hashtable CreateCaseInsensitiveHashtable(int capacity)
		{
			return new Hashtable(capacity, StringComparer.CurrentCultureIgnoreCase);
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x000857FD File Offset: 0x000839FD
		public static Hashtable CreateCaseInsensitiveHashtable(IDictionary d)
		{
			return new Hashtable(d, StringComparer.CurrentCultureIgnoreCase);
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x0008580A File Offset: 0x00083A0A
		public static SortedList CreateCaseInsensitiveSortedList()
		{
			return new SortedList(CaseInsensitiveComparer.Default);
		}
	}
}
