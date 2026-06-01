using System;

namespace System.Collections.Specialized
{
	// Token: 0x020004A6 RID: 1190
	public interface IOrderedDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x170007B5 RID: 1973
		object this[int index] { get; set; }

		// Token: 0x06002645 RID: 9797
		IDictionaryEnumerator GetEnumerator();

		// Token: 0x06002646 RID: 9798
		void Insert(int index, object key, object value);

		// Token: 0x06002647 RID: 9799
		void RemoveAt(int index);
	}
}
