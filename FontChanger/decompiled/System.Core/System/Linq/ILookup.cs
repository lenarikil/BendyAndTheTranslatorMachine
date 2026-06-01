using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x020000D7 RID: 215
	public interface ILookup<TKey, TElement> : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060007A8 RID: 1960
		int Count { get; }

		// Token: 0x170000E0 RID: 224
		IEnumerable<TElement> this[TKey key] { get; }

		// Token: 0x060007AA RID: 1962
		bool Contains(TKey key);
	}
}
