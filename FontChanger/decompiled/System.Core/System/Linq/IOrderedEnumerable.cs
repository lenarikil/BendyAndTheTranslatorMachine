using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x020000DB RID: 219
	public interface IOrderedEnumerable<out TElement> : IEnumerable<TElement>, IEnumerable
	{
		// Token: 0x060007CC RID: 1996
		IOrderedEnumerable<TElement> CreateOrderedEnumerable<TKey>(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending);
	}
}
